using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SIGH.Application.Common.Authorization;
using SIGH.Application.Interfaces;
using SIGH.Domain.Entities;
using SIGH.Domain.Enums;
using SIGH.Persistence.Context;
using SIGH.Persistence.Seeds;
using Microsoft.Extensions.Options;
using SIGH.Application.Options;
using SIGH.Application.Security;
using SIGH.Application.Users.Bootstrap;
using SIGH.Application.Users.SetupLink;
using Xunit;

namespace SIGH.UnitTests.Persistence;

public class DatabaseSeederTests
{
    private const string AdminEmail = "admin@sigh.test";

    private static SighDbContext CreateContext(string dbName) =>
        new(new DbContextOptionsBuilder<SighDbContext>().UseInMemoryDatabase(dbName).Options);

    /// <summary>
    /// Seeder com o serviço real do primeiro administrador. <paramref name="adminPassword"/> é a chave antiga
    /// Seed:AdminPassword: configurada ou não, é ignorada (ninguém conhece a senha do administrador).
    /// </summary>
    private static DatabaseSeeder CreateSeeder(SighDbContext context, string? adminPassword, string? adminEmail = AdminEmail, Mock<IAccountSetupLinkSender>? links = null,
        Microsoft.Extensions.Logging.ILogger<DatabaseSeeder>? logger = null)
    {
        var settings = new Dictionary<string, string?>
        {
            ["Seed:AdminEmail"] = adminEmail,
            ["Seed:DefaultCompanyName"] = "Empresa Teste",
            ["Seed:AdminPassword"] = adminPassword
        };
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();

        var hasher = new Mock<IPasswordHasher>();
        hasher.Setup(h => h.HashPassword(It.IsAny<string>())).Returns<string>(p => $"hashed:{p}");
        var random = new Mock<IRandomStringGenerator>();
        random.Setup(r => r.GenerateRandomString(It.IsAny<int>())).Returns("aleatoria-que-ninguem-conhece");
        var clock = new Mock<IDateTimeProvider>();
        clock.SetupGet(c => c.UtcNow).Returns(() => DateTimeOffset.UtcNow);

        var provisioner = new CompanyAdminProvisioner(
            context, hasher.Object, random.Object, clock.Object, (links ?? new Mock<IAccountSetupLinkSender>()).Object,
            Mock.Of<SIGH.Application.Email.IEmailOutbox>(), Mock.Of<ISecurityAuditLogger>(), Options.Create(new AuthOptions { AllowedEmailDomains = ["sigh.test"] }),
            NullLogger<CompanyAdminProvisioner>.Instance);

        return new DatabaseSeeder(context, hasher.Object, configuration, logger ?? NullLogger<DatabaseSeeder>.Instance, provisioner);
    }

    [Fact]
    public async Task SeedAsync_OnEmptyDatabase_CreatesPermissionsRoleCompanyAndAdmin()
    {
        var dbName = Guid.NewGuid().ToString();
        await using var context = CreateContext(dbName);
        var links = new Mock<IAccountSetupLinkSender>();

        await CreateSeeder(context, "SenhaForte@123", links: links).SeedAsync();

        context.Permissions.Select(p => p.Code).Should().BeEquivalentTo(PermissionCodes.All.Select(p => p.Code));

        var role = await context.Roles.SingleAsync(r => r.Name == DatabaseSeeder.AdministratorRoleName);
        (await PermissionsOf(context, SystemRoles.Administrator))
            .Should().BeEquivalentTo(SystemRoles.Find(SystemRoles.Administrator)!.Permissions);
        context.Roles.Select(r => r.Name).Should().BeEquivalentTo(SystemRoles.All.Select(r => r.Name));

        var company = await context.Companies.SingleAsync();
        company.Id.Should().Be(DatabaseSeeder.DefaultCompanyId);
        company.Name.Should().Be("Empresa Teste");

        var admin = await context.Users.Include(u => u.UserRoles).SingleAsync();
        admin.Email.Should().Be(AdminEmail);
        // A senha configurada (Seed:AdminPassword) é ignorada: a conta nasce com uma senha aleatória e o link.
        admin.PasswordHash.Should().Be("hashed:aleatoria-que-ninguem-conhece");
        admin.MustChangePassword.Should().BeTrue();
        admin.Status.Should().Be(UserStatus.PendingFirstAccess);
        admin.UserRoles.Should().ContainSingle(ur => ur.RoleId == role.Id && ur.CompanyId == DatabaseSeeder.DefaultCompanyId);
        links.Verify(l => l.SendAdministratorAccessAsync(It.Is<User>(u => u.Email == AdminEmail), "Empresa Teste", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task SeedAsync_EmailOutsideTheAllowedDomains_DoesNotCreateTheAdmin()
    {
        await using var context = CreateContext(Guid.NewGuid().ToString());

        await CreateSeeder(context, adminPassword: null, adminEmail: "admin@gmail.com").SeedAsync();

        (await context.Users.AnyAsync()).Should().BeFalse();
    }

    [Fact]
    public async Task SeedAsync_RunTwice_DoesNotDuplicateData()
    {
        var dbName = Guid.NewGuid().ToString();

        await using (var context = CreateContext(dbName))
            await CreateSeeder(context, "SenhaForte@123").SeedAsync();

        await using (var context = CreateContext(dbName))
        {
            await CreateSeeder(context, "SenhaForte@123").SeedAsync();

            (await context.Permissions.CountAsync()).Should().Be(PermissionCodes.All.Count);
            (await context.RolePermissions.CountAsync()).Should().Be(SystemRoles.All.Sum(r => r.Permissions.Count));
            (await context.Roles.CountAsync()).Should().Be(SystemRoles.All.Count);
            (await context.Companies.CountAsync()).Should().Be(1);
            (await context.Users.CountAsync()).Should().Be(1);
        }
    }

    [Fact]
    public async Task SeedAsync_WhenPermissionsAlreadyExistWithoutUsers_InsertsOnlyMissingOnes()
    {
        var dbName = Guid.NewGuid().ToString();
        await using var context = CreateContext(dbName);
        context.Permissions.Add(new Permission { Code = PermissionCodes.Users.View, Name = "x", Description = "x" });
        await context.SaveChangesAsync();

        await CreateSeeder(context, adminPassword: null).SeedAsync();

        (await context.Permissions.CountAsync()).Should().Be(PermissionCodes.All.Count);
        (await context.Permissions.CountAsync(p => p.Code == PermissionCodes.Users.View)).Should().Be(1);
    }

    [Fact]
    public async Task SeedAsync_WithoutAdminEmail_DoesNotCreateAdminButSeedsTheRest()
    {
        var dbName = Guid.NewGuid().ToString();
        await using var context = CreateContext(dbName);

        await CreateSeeder(context, adminPassword: null, adminEmail: null).SeedAsync();

        (await context.Users.AnyAsync()).Should().BeFalse();
        (await context.Permissions.CountAsync()).Should().Be(PermissionCodes.All.Count);
        (await context.Companies.AnyAsync(c => c.Id == DatabaseSeeder.DefaultCompanyId)).Should().BeTrue();
    }

    [Fact]
    public async Task SeedAsync_WhenAdminEmailChangesAfterAdminWasSeeded_DoesNotCreateSecondAdmin()
    {
        var dbName = Guid.NewGuid().ToString();
        await using (var context = CreateContext(dbName))
        {
            await CreateSeeder(context, adminPassword: "Senha@Inicial1").SeedAsync();
        }

        await using (var context = CreateContext(dbName))
        {
            var act = () => CreateSeeder(context, adminPassword: "Senha@Inicial1", adminEmail: "outro.admin@sigh.test").SeedAsync();

            await act.Should().NotThrowAsync();
            (await context.Users.Select(u => u.Email).ToListAsync()).Should().Equal(AdminEmail);
        }
    }

    [Fact]
    public async Task Administrator_OnlyManagesAccess_AndNeverReadsEmployeeOrMeasureData()
    {
        await using var context = CreateContext(Guid.NewGuid().ToString());
        await CreateSeeder(context, "SenhaForte@123").SeedAsync();

        var admin = await PermissionsOf(context, SystemRoles.Administrator);
        admin.Should().BeEquivalentTo(
        [
            PermissionCodes.Users.View, PermissionCodes.Users.Create, PermissionCodes.Users.ChangeStatus,
            PermissionCodes.Users.Unlock, PermissionCodes.Users.ManageRoles, PermissionCodes.ManagementUnits.Manage,
            PermissionCodes.InfractionTypes.View, PermissionCodes.InfractionTypes.Create, PermissionCodes.InfractionTypes.Update,
            PermissionCodes.InfractionTypes.Activate, PermissionCodes.InfractionTypes.Deactivate,
            PermissionCodes.Audit.ViewAccess,
            // Exceção decidida pelo cliente: o Administrador continua importando funcionários e histórico.
            PermissionCodes.Employees.Import, PermissionCodes.DisciplinaryHistory.Import,
        ]);
        admin.Should().NotContain(
        [
            PermissionCodes.Employees.View, PermissionCodes.DisciplinaryRecords.View, PermissionCodes.DisciplinaryRecords.ViewAll,
            PermissionCodes.DisciplinaryRecords.Register, PermissionCodes.DisciplinaryRecords.Approve,
            PermissionCodes.DisciplinaryReports.ViewDashboard, PermissionCodes.DisciplinaryReports.ViewMeasures,
            PermissionCodes.DisciplinaryReports.ViewEmployeeHistory, PermissionCodes.DisciplinaryReports.Export,
            PermissionCodes.Audit.View, PermissionCodes.Notifications.View,
        ]);
    }

    /// <summary>Os 13 códigos do processo em etapas removido (das Disciplinary.Cases.* só ficaram as duas de evidência).</summary>
    public static readonly string[] RemovedProcessPermissions =
    [
        "Disciplinary.Cases.View", "Disciplinary.Cases.Create", "Disciplinary.Cases.Open", "Disciplinary.Cases.StartInvestigation",
        "Disciplinary.Cases.SubmitForDecision", "Disciplinary.Cases.ApproveDecision", "Disciplinary.Cases.RejectDecision",
        "Disciplinary.Cases.AddOccurrence", "Disciplinary.Cases.AddEmployee", "Disciplinary.Cases.RecordDecision",
        "Disciplinary.Cases.ApplyMeasure", "Disciplinary.Cases.Cancel", "Disciplinary.Cases.Conclude",
    ];

    [Fact]
    public void TheStepByStepProcessPermissions_LeftTheCode_ExceptTheEvidenceOnes()
    {
        var codes = PermissionCodes.All.Select(p => p.Code).ToList();
        codes.Should().NotIntersectWith(RemovedProcessPermissions);
        codes.Where(c => c.StartsWith("Disciplinary.Cases.", StringComparison.Ordinal))
            .Should().BeEquivalentTo(PermissionCodes.DisciplinaryEvidences.AddEvidence, PermissionCodes.DisciplinaryEvidences.RemoveEvidence);
    }

    [Fact]
    public async Task NoSeededRole_ReceivesTheStepByStepProcessPermissions()
    {
        await using var context = CreateContext(Guid.NewGuid().ToString());
        await CreateSeeder(context, "SenhaForte@123").SeedAsync();

        var granted = await context.RolePermissions.Select(rp => rp.Permission.Code).Distinct().ToListAsync();
        granted.Should().NotIntersectWith(RemovedProcessPermissions);
        (await context.Permissions.Select(p => p.Code).ToListAsync()).Should().NotIntersectWith(RemovedProcessPermissions);
    }

    [Fact]
    public async Task ExistingDatabase_WithTheProcessPermissions_LosesThemFromEveryRole_AndLogsIt()
    {
        var dbName = Guid.NewGuid().ToString();
        await using (var context = CreateContext(dbName))
        {
            // Banco antigo: o Administrator com tudo (como o seed antigo dava), o RH – Registro com a de evidência e um
            // perfil que não é de sistema com as do processo.
            var admin = new Role { Name = SystemRoles.Administrator, Description = "antigo" };
            var registrar = new Role { Name = SystemRoles.HrRegistrar, Description = "antigo" };
            var custom = new Role { Name = "Comissao", Description = "perfil criado à mão" };
            context.Roles.AddRange(admin, registrar, custom);
            foreach (var code in RemovedProcessPermissions.Append(PermissionCodes.DisciplinaryEvidences.AddEvidence))
            {
                var permission = new Permission { Code = code, Name = code, Description = code };
                context.Permissions.Add(permission);
                context.RolePermissions.Add(new RolePermission { RoleId = admin.Id, PermissionId = permission.Id });
                if (code == PermissionCodes.DisciplinaryEvidences.AddEvidence)
                    context.RolePermissions.Add(new RolePermission { RoleId = registrar.Id, PermissionId = permission.Id });
                else if (code is "Disciplinary.Cases.View" or "Disciplinary.Cases.Create")
                    context.RolePermissions.Add(new RolePermission { RoleId = custom.Id, PermissionId = permission.Id });
            }
            await context.SaveChangesAsync();
        }

        var logger = new ListLogger();
        await using (var context = CreateContext(dbName))
        {
            await CreateSeeder(context, "SenhaForte@123", logger: logger).SeedAsync();

            // Nenhum perfil fica com as do processo; a de evidência continua no RH – Registro.
            (await context.RolePermissions.Select(rp => rp.Permission.Code).ToListAsync()).Should().NotIntersectWith(RemovedProcessPermissions);
            (await PermissionsOf(context, SystemRoles.HrRegistrar)).Should().Contain(PermissionCodes.DisciplinaryEvidences.AddEvidence);
            (await PermissionsOf(context, "Comissao")).Should().BeEmpty();

            // Retirada lógica: os vínculos e as permissões ficam na história, excluídos.
            var removed = await context.RolePermissions.IgnoreQueryFilters().Include(rp => rp.Permission).Include(rp => rp.Role)
                .Where(rp => RemovedProcessPermissions.Contains(rp.Permission.Code)).ToListAsync();
            removed.Should().HaveCount(RemovedProcessPermissions.Length + 2).And.OnlyContain(rp => rp.IsDeleted);
            (await context.Permissions.IgnoreQueryFilters().Where(p => RemovedProcessPermissions.Contains(p.Code)).ToListAsync())
                .Should().HaveCount(RemovedProcessPermissions.Length).And.OnlyContain(p => p.IsDeleted);
        }

        logger.Messages.Should().Contain(m => m.StartsWith("Seed: 13 permissões que saíram do código foram desativadas: Disciplinary.Cases.AddEmployee"));
        logger.Messages.Should().Contain($"Seed: perfil Administrator: 13 permissões que saíram do código retiradas: {string.Join(", ", RemovedProcessPermissions.Order(StringComparer.Ordinal))}.");
        logger.Messages.Should().Contain("Seed: perfil Comissao: 2 permissões que saíram do código retiradas: Disciplinary.Cases.Create, Disciplinary.Cases.View.");
        logger.Messages.Should().NotContain(m => m.StartsWith("Seed: perfil HrRegistrar: ") && m.Contains("saíram do código"));

        // Segunda inicialização: nada mais a retirar.
        var again = new ListLogger();
        await using (var context = CreateContext(dbName))
            await CreateSeeder(context, "SenhaForte@123", logger: again).SeedAsync();
        again.Messages.Should().NotContain(m => m.Contains("saíram do código"));
    }

    private sealed class ListLogger : Microsoft.Extensions.Logging.ILogger<DatabaseSeeder>
    {
        public List<string> Messages { get; } = [];
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(Microsoft.Extensions.Logging.LogLevel logLevel) => true;
        public void Log<TState>(Microsoft.Extensions.Logging.LogLevel logLevel, Microsoft.Extensions.Logging.EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
            Messages.Add(formatter(state, exception));
    }

    [Fact]
    public async Task OnlyTheManagerAndTheAdministrator_HaveNoFullScope()
    {
        await using var context = CreateContext(Guid.NewGuid().ToString());
        await CreateSeeder(context, "SenhaForte@123").SeedAsync();

        foreach (var role in SystemRoles.All)
        {
            var permissions = await PermissionsOf(context, role.Name);
            permissions.Should().BeEquivalentTo(role.Permissions, $"o perfil {role.Name} fica exatamente com a lista fixa");
            permissions.Contains(PermissionCodes.DisciplinaryRecords.ViewAll).Should().Be(role.Name is not (SystemRoles.Manager or SystemRoles.Administrator));
        }
    }

    [Fact]
    public async Task ExistingAdministratorWithAllPermissions_LosesTheExtraOnes_AndStaysAdministrator()
    {
        var dbName = Guid.NewGuid().ToString();
        await using (var context = CreateContext(dbName))
        {
            // Banco antigo: o seed dava TODAS as permissões ao Administrator.
            var role = new Role { Name = DatabaseSeeder.AdministratorRoleName, Description = "antigo" };
            context.Roles.Add(role);
            foreach (var definition in PermissionCodes.All)
            {
                var permission = new Permission { Code = definition.Code, Name = definition.Name, Description = definition.Description };
                context.Permissions.Add(permission);
                context.RolePermissions.Add(new RolePermission { RoleId = role.Id, PermissionId = permission.Id });
            }
            await context.SaveChangesAsync();
        }

        await using (var context = CreateContext(dbName))
        {
            await CreateSeeder(context, "SenhaForte@123").SeedAsync();

            (await PermissionsOf(context, SystemRoles.Administrator))
                .Should().BeEquivalentTo(SystemRoles.Find(SystemRoles.Administrator)!.Permissions);
            // Retirada lógica: o vínculo antigo fica na história.
            (await context.RolePermissions.IgnoreQueryFilters().CountAsync(rp => rp.IsDeleted)).Should().BeGreaterThan(0);
            var admin = await context.Users.Include(u => u.UserRoles).ThenInclude(ur => ur.Role).SingleAsync();
            admin.UserRoles.Select(ur => ur.Role.Name).Should().Equal(SystemRoles.Administrator);
        }
    }

    private static Task<List<string>> PermissionsOf(SIGH.Persistence.Context.SighDbContext context, string roleName) =>
        context.RolePermissions.Where(rp => rp.Role.Name == roleName).Select(rp => rp.Permission.Code).ToListAsync();
}

using System.Net.Http.Headers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SIGH.Application.Interfaces;
using SIGH.Domain.Entities;
using SIGH.Domain.Enums;
using SIGH.Persistence.Context;

namespace SIGH.IntegrationTests.Infrastructure;

/// <summary>Usuário de teste criado com os perfis de sistema reais (e gerências).</summary>
public sealed record TestUser(Guid Id, string Email);

/// <summary>Perfil a atribuir; sem empresa, vale na USGA (a empresa dos dados de antes da multiempresa).</summary>
public sealed record RoleGrant(string Role, DateTimeOffset? ValidFrom = null, DateTimeOffset? ValidUntil = null, Guid? CompanyId = null);

public static class AccessTestHelpers
{
    /// <summary>Cria um usuário ativo, com senha <see cref="CustomWebApplicationFactory.DefaultPassword"/>.</summary>
    public static async Task<TestUser> CreateUserAsync(
        CustomWebApplicationFactory factory,
        string email,
        IEnumerable<RoleGrant> roles,
        params string[] managementUnitCodes)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SighDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

        var user = new User(Guid.NewGuid())
        {
            FullName = email.Split('@')[0],
            Email = email,
            Cpf = Random.Shared.NextInt64(10_000_000_000, 99_999_999_999).ToString(),
            PasswordHash = hasher.HashPassword(CustomWebApplicationFactory.DefaultPassword),
            Status = UserStatus.Active,
            MustChangePassword = false
        };
        var grants = roles.ToList();
        user.CreatedInCompanyId = grants.FirstOrDefault()?.CompanyId ?? SIGH.Persistence.Seeds.DatabaseSeeder.DefaultCompanyId;
        db.Users.Add(user);

        foreach (var grant in grants)
        {
            var role = await db.Roles.SingleAsync(r => r.Name == grant.Role);
            db.UserRoles.Add(new UserRole
            {
                UserId = user.Id, RoleId = role.Id, ValidFrom = grant.ValidFrom, ValidUntil = grant.ValidUntil,
                CompanyId = grant.CompanyId ?? SIGH.Persistence.Seeds.DatabaseSeeder.DefaultCompanyId
            });
        }

        foreach (var code in managementUnitCodes)
        {
            var unit = await db.ManagementUnits.SingleAsync(m => m.Code == code);
            db.UserManagementUnits.Add(new UserManagementUnit { UserId = user.Id, ManagementUnitId = unit.Id });
        }

        await db.SaveChangesAsync();
        return new TestUser(user.Id, email);
    }

    public static Task<TestUser> CreateUserAsync(CustomWebApplicationFactory factory, string email, string role, params string[] managementUnitCodes) =>
        CreateUserAsync(factory, email, [new RoleGrant(role)], managementUnitCodes);

    /// <summary>Cliente autenticado (login real, token no header) e, se informada, a empresa ativa (X-SIGH-Company).</summary>
    public static async Task<HttpClient> LoginAsync(CustomWebApplicationFactory factory, string email, string? company = null)
    {
        var client = factory.CreateClient();
        var (login, _) = await AuthTestHelpers.LoginAsync(client, email, CustomWebApplicationFactory.DefaultPassword);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login.AccessToken);
        if (company is not null)
            client.DefaultRequestHeaders.Add(SIGH.Application.Common.Authorization.ICompanyContext.HeaderName, company);
        return client;
    }

    /// <summary>Perfil só de teste com as permissões informadas (idempotente).</summary>
    public static async Task<string> CreateRoleAsync(CustomWebApplicationFactory factory, string name, params string[] permissions)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SighDbContext>();
        if (!await db.Roles.AnyAsync(r => r.Name == name))
        {
            var role = new Role(Guid.NewGuid()) { Name = name, Description = "Somente testes" };
            db.Roles.Add(role);
            foreach (var permission in await db.Permissions.Where(p => permissions.Contains(p.Code)).ToListAsync())
                db.RolePermissions.Add(new RolePermission(Guid.NewGuid()) { RoleId = role.Id, PermissionId = permission.Id });
            await db.SaveChangesAsync();
        }
        return name;
    }

    /// <summary>Fixture admin@sigh.test (Administrador + perfil de teste com tudo).</summary>
    public static Task<HttpClient> FixtureAdminAsync(CustomWebApplicationFactory factory) => LoginAsync(factory, "admin@sigh.test");
}

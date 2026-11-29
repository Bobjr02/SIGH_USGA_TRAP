using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SIGH.Application.Common.Authorization;
using SIGH.Domain.Enums;
using SIGH.IntegrationTests.Infrastructure;
using SIGH.Persistence.Context;
using Xunit;

namespace SIGH.IntegrationTests;

/// <summary>
/// Regras dos validadores que não eram executados e passaram a valer com o RequestValidation: cada uma devolve 400 no
/// formato de erro de validação da API (title "Erro de Validação de Parâmetros", a mensagem no detail e em
/// validationErrors, por campo). Pelo menos uma por validador corrigido.
/// </summary>
public class RequestValidationRulesTests : IntegrationTestBase
{
    public RequestValidationRulesTests(CustomWebApplicationFactory factory) : base(factory) { }

    private static async Task ShouldBeValidationErrorAsync(HttpResponseMessage response, string field, string message)
    {
        var body = await response.Content.ReadAsStringAsync();
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest, body);
        var root = JsonDocument.Parse(body).RootElement;
        root.GetProperty("title").GetString().Should().Be("Erro de Validação de Parâmetros");
        root.GetProperty("detail").GetString().Should().Contain(message, "a tela mostra o detail");
        root.GetProperty("validationErrors").GetProperty(field).EnumerateArray().Select(e => e.GetString()).Should().Contain(message);
    }

    private async Task<Guid> RoleIdAsync(string name)
    {
        await using var scope = Factory.Services.CreateAsyncScope();
        return (await scope.ServiceProvider.GetRequiredService<SighDbContext>().Roles.SingleAsync(r => r.Name == name)).Id;
    }

    // LoginRequestValidator

    [Fact]
    public async Task Login_WithAnEmptyEmail_Is400_WithTheFieldMessage()
    {
        // Antes: e-mail vazio ia até o banco e voltava "E-mail ou senha inválidos." (nulo o MVC já recusava).
        var response = await Factory.CreateClient().PostAsJsonAsync("/api/v1/auth/login", new { email = "", password = "Qualquer@123" });

        await ShouldBeValidationErrorAsync(response, "Email", "E-mail corporativo é obrigatório.");
    }

    [Fact]
    public async Task Login_WithAnInvalidEmailFormat_Is400()
    {
        var response = await Factory.CreateClient().PostAsJsonAsync("/api/v1/auth/login", new { email = "nao-e-um-email", password = "Qualquer@123" });

        await ShouldBeValidationErrorAsync(response, "Email", "Formato de e-mail inválido.");
    }

    [Fact]
    public async Task Login_WithAnEmptyPassword_Is400_AndDoesNotCountAsAFailedAttempt()
    {
        // Antes: senha vazia seguia como senha errada e somava tentativa falha (até bloquear a conta).
        var response = await Factory.CreateClient().PostAsJsonAsync("/api/v1/auth/login", new { email = "admin@sigh.test", password = "" });

        await ShouldBeValidationErrorAsync(response, "Password", "A senha é obrigatória.");
        await using var scope = Factory.Services.CreateAsyncScope();
        var admin = await scope.ServiceProvider.GetRequiredService<SighDbContext>().Users.AsNoTracking().SingleAsync(u => u.Email == "admin@sigh.test");
        admin.FailedLoginAttempts.Should().Be(0);
    }

    // ForgotPasswordRequestValidator

    [Fact]
    public async Task ForgotPassword_WithAnInvalidEmailFormat_Is400()
    {
        // Antes: qualquer texto entrava na fila de recuperação e respondia 200.
        var response = await Factory.CreateClient().PostAsJsonAsync("/api/v1/auth/forgot-password", new { email = "nao-e-um-email" });

        await ShouldBeValidationErrorAsync(response, "Email", "Formato de e-mail inválido.");
    }

    [Fact]
    public async Task ForgotPassword_WithoutEmail_Is400()
    {
        var response = await Factory.CreateClient().PostAsJsonAsync("/api/v1/auth/forgot-password", new { email = "" });

        await ShouldBeValidationErrorAsync(response, "Email", "E-mail corporativo é obrigatório.");
    }

    // CreateUserRequestValidator

    [Fact]
    public async Task CreateUser_WithoutProfiles_Is400()
    {
        // Antes: a lista de perfis vazia passava e criava uma conta sem perfil nenhum.
        using var admin = await AccessTestHelpers.FixtureAdminAsync(Factory);

        var response = await admin.PostAsJsonAsync("/api/v1/users", new
        {
            fullName = "SEM PERFIL TESTE", email = "sem.perfil@sigh.test", cpf = "39053344705",
            roleIds = Array.Empty<Guid>(), managementUnitIds = Array.Empty<Guid>()
        });

        await ShouldBeValidationErrorAsync(response, "RoleIds", "Atribua ao menos um perfil (Role) para o usuário.");
        await using var scope = Factory.Services.CreateAsyncScope();
        (await scope.ServiceProvider.GetRequiredService<SighDbContext>().Users.AnyAsync(u => u.Email == "sem.perfil@sigh.test")).Should().BeFalse();
    }

    [Fact]
    public async Task CreateUser_WithoutAName_Is400()
    {
        using var admin = await AccessTestHelpers.FixtureAdminAsync(Factory);

        var response = await admin.PostAsJsonAsync("/api/v1/users", new
        {
            fullName = "", email = "sem.nome@sigh.test", cpf = "39053344705",
            roleIds = new[] { await RoleIdAsync(SystemRoles.HrRegistrar) }, managementUnitIds = Array.Empty<Guid>()
        });

        await ShouldBeValidationErrorAsync(response, "FullName", "Nome completo é obrigatório.");
    }

    [Fact]
    public async Task CreateUser_WithACpfThatIsNot11Digits_Is400()
    {
        using var admin = await AccessTestHelpers.FixtureAdminAsync(Factory);

        var response = await admin.PostAsJsonAsync("/api/v1/users", new
        {
            fullName = "CPF CURTO TESTE", email = "cpf.curto@sigh.test", cpf = "123",
            roleIds = new[] { await RoleIdAsync(SystemRoles.HrRegistrar) }, managementUnitIds = Array.Empty<Guid>()
        });

        await ShouldBeValidationErrorAsync(response, "Cpf", "CPF deve conter exatamente 11 dígitos numéricos.");
    }

    [Fact]
    public async Task CreateUser_WithATechnicalCpf_IsRefusedByTheValidator()
    {
        // A regra do CPF técnico ficou só no validador (o CreateUserService não a repete mais).
        using var admin = await AccessTestHelpers.FixtureAdminAsync(Factory);

        var response = await admin.PostAsJsonAsync("/api/v1/users", new
        {
            fullName = "CPF TECNICO TESTE", email = "cpf.tecnico.2@sigh.test", cpf = "00000000055",
            roleIds = new[] { await RoleIdAsync(SystemRoles.HrRegistrar) }, managementUnitIds = Array.Empty<Guid>()
        });

        await ShouldBeValidationErrorAsync(response, "Cpf", "CPF inválido: esta faixa é reservada às contas técnicas do sistema.");
    }

    // ChangeUserStatusRequestValidator

    [Fact]
    public async Task ChangeUserStatus_WithAStatusOutOfTheList_Is400_AndKeepsTheStatus()
    {
        // Antes: newStatus = 99 era gravado como está.
        var target = await AccessTestHelpers.CreateUserAsync(Factory, "status.invalido@sigh.test", SystemRoles.HrRegistrar);
        using var admin = await AccessTestHelpers.FixtureAdminAsync(Factory);

        var response = await admin.PatchAsJsonAsync($"/api/v1/users/{target.Id}/status", new { userId = target.Id, newStatus = 99, reason = "Teste de status inválido." });

        await ShouldBeValidationErrorAsync(response, "NewStatus", "Status informado é inválido.");
        await using var scope = Factory.Services.CreateAsyncScope();
        (await scope.ServiceProvider.GetRequiredService<SighDbContext>().Users.AsNoTracking().SingleAsync(u => u.Id == target.Id))
            .Status.Should().Be(UserStatus.Active);
    }

    [Fact]
    public async Task ChangeUserStatus_WithoutAReason_Is400()
    {
        var target = await AccessTestHelpers.CreateUserAsync(Factory, "status.sem.motivo@sigh.test", SystemRoles.HrRegistrar);
        using var admin = await AccessTestHelpers.FixtureAdminAsync(Factory);

        var response = await admin.PatchAsJsonAsync($"/api/v1/users/{target.Id}/status", new { userId = target.Id, newStatus = (int)UserStatus.Inactive, reason = "" });

        await ShouldBeValidationErrorAsync(response, "Reason", "A justificativa para alteração de status é obrigatória.");
    }

    [Fact]
    public async Task ChangeUserStatus_AsTheScreenSendsIt_StillWorks()
    {
        // O que a tela de usuário envia hoje (UserDetailPage): continua aceito.
        var target = await AccessTestHelpers.CreateUserAsync(Factory, "status.ok@sigh.test", SystemRoles.HrRegistrar);
        using var admin = await AccessTestHelpers.FixtureAdminAsync(Factory);

        var response = await admin.PatchAsJsonAsync($"/api/v1/users/{target.Id}/status",
            new { userId = target.Id, newStatus = (int)UserStatus.Inactive, reason = "Desativado pelo administrador." });

        response.StatusCode.Should().Be(HttpStatusCode.OK, await response.Content.ReadAsStringAsync());
    }

    // Validadores que já rodavam dentro do caso de uso: agora pelo mesmo caminho, no mesmo formato.

    [Fact]
    public async Task InfractionType_InvalidCreate_UsesTheSameValidationErrorFormat()
    {
        using var admin = await AccessTestHelpers.FixtureAdminAsync(Factory);

        var response = await admin.PostAsJsonAsync("/api/v1/infraction-types", new { code = "", name = "Sem código", defaultSeverity = 2 });

        var body = await response.Content.ReadAsStringAsync();
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest, body);
        var root = JsonDocument.Parse(body).RootElement;
        root.GetProperty("title").GetString().Should().Be("Erro de Validação de Parâmetros");
        root.GetProperty("validationErrors").TryGetProperty("Code", out _).Should().BeTrue(body);
    }
}

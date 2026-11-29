using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SIGH.Api.Contracts.Auth;
using SIGH.Application.Authentication.Login;
using SIGH.Application.Common.Models;
using SIGH.Application.Users.ChangeStatus;
using SIGH.Application.Users.CreateUser;
using SIGH.Application.Users.UnlockUser;
using SIGH.Domain.Enums;
using Xunit;

namespace SIGH.IntegrationTests;

public class UsersEndpointsTests : IntegrationTestBase
{
    private readonly HttpClient _client;

    public UsersEndpointsTests(CustomWebApplicationFactory factory)
        : base(factory)
    {
        _client = factory.CreateClient();
    }

    private async Task AuthenticateAsync()
    {
        var loginRequest = new LoginRequest("admin@sigh.test", "Admin@123456");
        var loginResponse = await _client.PostAsJsonAsync("/api/v1/auth/login", loginRequest);
        var loginResult = await loginResponse.Content.ReadFromJsonAsync<Result<LoginHttpResponse>>();

        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", loginResult!.Data!.AccessToken);
    }

    private async Task<Guid> HrRegistrarRoleIdAsync()
    {
        await using var scope = Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SIGH.Persistence.Context.SighDbContext>();
        return await db.Roles.Where(r => r.Name == SIGH.Application.Common.Authorization.SystemRoles.HrRegistrar).Select(r => r.Id).SingleAsync();
    }

    [Fact]
    public async Task CreateUser_WithValidData_Returns201Created()
    {
        // Arrange
        await AuthenticateAsync();

        var request = new CreateUserRequest(
            FullName: "Novo Usuario Teste",
            Email: $"novo.usuario.{Guid.NewGuid():N}@sigh.test",
            Cpf: "99988877766",
            RoleIds: new List<Guid> { await HrRegistrarRoleIdAsync() } // ao menos um perfil (CreateUserRequestValidator)
        );

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/users", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var result = await response.Content.ReadFromJsonAsync<Result<CreateUserResponse>>();
        result.Should().NotBeNull();
        result!.Success.Should().BeTrue();
        result.Data!.Id.Should().NotBeEmpty();
    }

    [Fact]
    public async Task UnlockUser_LockedUser_Returns200OK()
    {
        // Arrange
        await AuthenticateAsync();

        // Obtém a lista de usuários para encontrar o ID do usuário bloqueado
        var usersResponse = await _client.GetAsync("/api/v1/users");
        var usersResult = await usersResponse.Content.ReadFromJsonAsync<Result<SIGH.Application.Users.GetUsers.PagedList<SIGH.Application.Users.GetUsers.UserSummaryDto>>>();
        var lockedUser = usersResult!.Data!.Items.FirstOrDefault(u => u.Email == "locked@sigh.test");

        lockedUser.Should().NotBeNull();

        var unlockRequest = new UnlockUserRequest(
            UserId: Guid.NewGuid(),
            UnlockedByUserId: Guid.NewGuid());

        // Act
        var response = await _client.PostAsJsonAsync($"/api/v1/users/{lockedUser!.Id}/unlock", unlockRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<Result<UnlockUserResponse>>();
        result.Should().NotBeNull();
        result!.Success.Should().BeTrue();
        result.Data!.Success.Should().BeTrue();
    }

    [Fact]
    public async Task ChangeStatus_ActiveUser_Returns200OK()
    {
        // Arrange
        await AuthenticateAsync();

        var usersResponse = await _client.GetAsync("/api/v1/users");
        var usersResult = await usersResponse.Content.ReadFromJsonAsync<Result<SIGH.Application.Users.GetUsers.PagedList<SIGH.Application.Users.GetUsers.UserSummaryDto>>>();
        // Ninguém altera o próprio status: o admin desativa outro usuário (o aprovador).
        var adminUser = usersResult!.Data!.Items.FirstOrDefault(u => u.Email == "approver@sigh.test");

        adminUser.Should().NotBeNull();

        var statusRequest = new ChangeUserStatusRequest(
            UserId: Guid.NewGuid(),
            NewStatus: UserStatus.Inactive,
            Reason: "Inativação solicitada para teste de integração."
        );

        // Act
        var response = await _client.PatchAsync($"/api/v1/users/{adminUser!.Id}/status", JsonContent.Create(statusRequest));

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<Result<ChangeUserStatusResponse>>();
        result.Should().NotBeNull();
        result!.Success.Should().BeTrue();
        result.Data!.Success.Should().BeTrue();
    }
}

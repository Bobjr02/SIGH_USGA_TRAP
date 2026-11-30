using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using SIGH.IntegrationTests.Infrastructure;
using Xunit;

namespace SIGH.IntegrationTests;

/// <summary>
/// O processo disciplinar em etapas (/api/v1/disciplinary-cases) foi removido: o SIGH só registra e aprova medidas.
/// De /api/v1/disciplinary-cases só sobram as rotas que as telas da medida usam (anexo, arquivo e trilha de auditoria).
/// </summary>
public class LegacyProcessRemovedTests : IntegrationTestBase
{
    public LegacyProcessRemovedTests(CustomWebApplicationFactory factory) : base(factory) { }

    /// <summary>As únicas rotas que restam sob /api/v1/disciplinary-cases.</summary>
    private static readonly string[] Remaining =
    [
        "DELETE /api/v1/disciplinary-cases/{caseId:guid}/evidences/{evidenceId:guid}",
        "GET /api/v1/disciplinary-cases/{caseId:guid}/evidences/{evidenceId:guid}/file",
        "GET /api/v1/disciplinary-cases/{id:guid}/audit-trail",
        "POST /api/v1/disciplinary-cases/{caseId:guid}/evidences/{evidenceId:guid}/file",
        "POST /api/v1/disciplinary-cases/{id:guid}/evidences",
    ];

    /// <summary>As rotas do processo em etapas que existiam e foram removidas.</summary>
    public static TheoryData<string, string> RemovedRoutes() => new()
    {
        { "POST", "/api/v1/disciplinary-cases" },
        { "GET", "/api/v1/disciplinary-cases" },
        { "GET", "/api/v1/disciplinary-cases/{id}" },
        { "POST", "/api/v1/disciplinary-cases/{id}/open" },
        { "POST", "/api/v1/disciplinary-cases/{id}/start-investigation" },
        { "POST", "/api/v1/disciplinary-cases/{id}/submit-for-decision" },
        { "POST", "/api/v1/disciplinary-cases/{id}/approve-decision" },
        { "POST", "/api/v1/disciplinary-cases/{id}/reject-decision" },
        { "POST", "/api/v1/disciplinary-cases/{id}/occurrences" },
        { "POST", "/api/v1/disciplinary-cases/{id}/employees" },
        { "POST", "/api/v1/disciplinary-cases/{id}/decisions" },
        { "POST", "/api/v1/disciplinary-cases/{id}/measures" },
        { "POST", "/api/v1/disciplinary-cases/{id}/cancel" },
        { "POST", "/api/v1/disciplinary-cases/{id}/conclude" },
    };

    [Fact]
    public void OnlyTheAttachmentAndAuditRoutes_RemainUnderDisciplinaryCases()
    {
        _ = Factory.CreateClient(); // sobe o host
        var routes = Factory.Services.GetRequiredService<EndpointDataSource>().Endpoints
            .OfType<RouteEndpoint>()
            .Where(e => e.RoutePattern.RawText!.TrimStart('/').StartsWith("api/v1/disciplinary-cases", StringComparison.Ordinal))
            .SelectMany(e => (e.Metadata.GetMetadata<HttpMethodMetadata>()?.HttpMethods ?? ["GET"])
                .Select(m => $"{m} /{e.RoutePattern.RawText!.TrimStart('/')}"))
            .Distinct()
            .Order(StringComparer.Ordinal);

        routes.Should().Equal(Remaining);
    }

    [Theory]
    [MemberData(nameof(RemovedRoutes))]
    public async Task RemovedRoute_AnswersNotFound_EvenForAUserWithEveryPermission(string method, string route)
    {
        // admin@sigh.test tem o perfil de teste com TODAS as permissões que existem.
        using var client = await AccessTestHelpers.LoginAsync(Factory, "admin@sigh.test");
        var request = new HttpRequestMessage(new HttpMethod(method), route.Replace("{id}", Guid.NewGuid().ToString()));
        if (method == "POST")
            request.Content = JsonContent.Create(new { reason = "sonda", title = "sonda" });

        var response = await client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound, $"{method} {route} não existe mais");
    }
}

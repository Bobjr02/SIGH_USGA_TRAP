using System.Reflection;
using System.Security.Claims;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SIGH.Api.Controllers;
using SIGH.Application.Common.Models;
using SIGH.Application.Disciplinary.Evidences;
using SIGH.Domain.Disciplinary.Enums;
using SIGH.Infrastructure.Authorization;
using Xunit;

namespace SIGH.UnitTests.Disciplinary.Controllers;

/// <summary>
/// O que restou de /api/v1/disciplinary-cases: o registro do anexo da medida e a trilha de auditoria dela.
/// </summary>
public class DisciplinaryCasesControllerTests
{
    private readonly Mock<IAddEvidenceUseCase> _addEvidenceUseCaseMock = new();
    private readonly DisciplinaryCasesController _controller;
    private readonly Guid _actorUserId = Guid.NewGuid();

    public DisciplinaryCasesControllerTests()
    {
        _controller = new DisciplinaryCasesController(_addEvidenceUseCaseMock.Object);

        // Usuário autenticado: o ator deve vir deste token.
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(
                    new[] { new Claim(ClaimTypes.NameIdentifier, _actorUserId.ToString()) },
                    "TestAuth"))
            }
        };
    }

    [Fact]
    public async Task AddEvidence_WhenSuccessful_ShouldReturnOk_WithTheActorFromTheToken()
    {
        var caseId = Guid.NewGuid();
        var request = new DisciplinaryCasesController.AddEvidenceHttpRequest(EvidenceType.Document, "Relatório de catraca", DateTimeOffset.UtcNow);
        var response = new AddEvidenceResponse(Guid.NewGuid(), caseId, request.EvidenceType, EvidenceStatus.PendingVerification, request.CollectedAt);

        _addEvidenceUseCaseMock
            .Setup(x => x.ExecuteAsync(It.Is<AddEvidenceRequest>(r => r.DisciplinaryCaseId == caseId && r.CollectedByUserId == _actorUserId), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<AddEvidenceResponse>.Ok(response));

        var actionResult = await _controller.AddEvidence(caseId, request, CancellationToken.None);

        actionResult.Result.Should().BeOfType<OkObjectResult>().Which.StatusCode.Should().Be(StatusCodes.Status200OK);
    }

    [Fact]
    public async Task AddEvidence_WhenTheCaseDoesNotExist_ShouldReturnNotFound()
    {
        var request = new DisciplinaryCasesController.AddEvidenceHttpRequest(EvidenceType.Document, "Carta", DateTimeOffset.UtcNow);
        _addEvidenceUseCaseMock
            .Setup(x => x.ExecuteAsync(It.IsAny<AddEvidenceRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<AddEvidenceResponse>.Failure("Processo disciplinar não encontrado.", "SIGH.DISCIPLINARY.CASE_NOT_FOUND"));

        var actionResult = await _controller.AddEvidence(Guid.NewGuid(), request, CancellationToken.None);

        actionResult.Result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task AddEvidence_WhenTheOccurrenceIsFromAnotherCase_ShouldReturnBadRequest()
    {
        var request = new DisciplinaryCasesController.AddEvidenceHttpRequest(EvidenceType.Document, "Carta", DateTimeOffset.UtcNow, Guid.NewGuid());
        _addEvidenceUseCaseMock
            .Setup(x => x.ExecuteAsync(It.IsAny<AddEvidenceRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<AddEvidenceResponse>.Failure("A ocorrência informada não pertence a este processo disciplinar.", "SIGH.DISCIPLINARY.OCCURRENCE_NOT_FOUND"));

        var actionResult = await _controller.AddEvidence(Guid.NewGuid(), request, CancellationToken.None);

        actionResult.Result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Theory]
    [InlineData(nameof(DisciplinaryCasesController.AddEvidence), "Disciplinary.Cases.AddEvidence")]
    [InlineData(nameof(DisciplinaryCasesController.GetAuditTrail), "Audit.View")]
    public void ControllerMethods_ShouldHaveCorrectPermissionAttributes(string methodName, string expectedPermission)
    {
        var method = typeof(DisciplinaryCasesController).GetMethod(methodName, BindingFlags.Public | BindingFlags.Instance);

        method.Should().NotBeNull($"Método {methodName} deve existir no controller");
        method!.GetCustomAttribute<PermissionAttribute>()!.Permission.Should().Be(expectedPermission);
    }

    [Fact]
    public void OnlyTheAttachmentAndTheAuditTrail_Remain()
    {
        var actions = typeof(DisciplinaryCasesController)
            .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Select(m => m.Name);

        actions.Should().BeEquivalentTo(nameof(DisciplinaryCasesController.AddEvidence), nameof(DisciplinaryCasesController.GetAuditTrail));
    }
}

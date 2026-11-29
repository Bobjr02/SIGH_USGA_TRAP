using FluentAssertions;
using Moq;
using SIGH.Application.Common.Interfaces;
using SIGH.Application.Disciplinary.Common;
using SIGH.Application.Disciplinary.Evidences;
using SIGH.Application.Interfaces.Repositories.Disciplinary;
using SIGH.Domain.Disciplinary.Entities;
using SIGH.Domain.Disciplinary.Enums;
using Xunit;

namespace SIGH.UnitTests.Disciplinary.UseCases;

/// <summary>Registro do anexo (evidência) de uma medida.</summary>
public class AddEvidenceUseCaseTests
{
    private readonly Mock<IApplicationDbContext> _contextMock = new();
    private readonly Mock<IDisciplinaryCaseRepository> _caseRepositoryMock = new();
    private readonly AddEvidenceUseCase _useCase;
    private readonly DateTimeOffset _now = new(2026, 7, 26, 12, 0, 0, TimeSpan.Zero);

    public AddEvidenceUseCaseTests()
    {
        _useCase = new AddEvidenceUseCase(_contextMock.Object, _caseRepositoryMock.Object);
    }

    private DisciplinaryCase NewRecord(Guid userId) => DisciplinaryCase.Create(
        caseNumber: "MED-EVI-01",
        companyId: Guid.NewGuid(),
        title: "Título",
        description: "Descrição",
        openedAt: _now,
        openedByUserId: userId,
        kind: DisciplinaryCaseKind.Record);

    [Fact]
    public async Task AddEvidence_WithValidInput_ShouldAddAndSave()
    {
        var userId = Guid.NewGuid();
        var record = NewRecord(userId);
        _caseRepositoryMock.Setup(r => r.GetByIdWithDetailsAsync(record.Id, It.IsAny<CancellationToken>())).ReturnsAsync(record);

        var result = await _useCase.ExecuteAsync(new AddEvidenceRequest(record.Id, EvidenceType.Document, "E-mail impresso", userId, _now));

        result.Success.Should().BeTrue();
        record.Evidences.Should().ContainSingle().Which.Status.Should().Be(EvidenceStatus.PendingVerification);
        _contextMock.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AddEvidence_WhenTheRecordDoesNotExist_ReturnsNotFound_AndSavesNothing()
    {
        var result = await _useCase.ExecuteAsync(new AddEvidenceRequest(Guid.NewGuid(), EvidenceType.Document, "Carta", Guid.NewGuid(), _now));

        result.Success.Should().BeFalse();
        result.ErrorCode.Should().Be(DisciplinaryErrors.DisciplinaryCaseNotFound);
        _contextMock.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task AddEvidence_WithAnOccurrenceFromAnotherRecord_IsRefused()
    {
        var userId = Guid.NewGuid();
        var record = NewRecord(userId);
        _caseRepositoryMock.Setup(r => r.GetByIdWithDetailsAsync(record.Id, It.IsAny<CancellationToken>())).ReturnsAsync(record);

        var result = await _useCase.ExecuteAsync(new AddEvidenceRequest(record.Id, EvidenceType.Document, "Carta", userId, _now, OccurrenceId: Guid.NewGuid()));

        result.Success.Should().BeFalse();
        result.ErrorCode.Should().Be(DisciplinaryErrors.OccurrenceNotFound);
        record.Evidences.Should().BeEmpty();
    }
}

using FluentValidation;
using SIGH.Application.Common.Interfaces;
using SIGH.Application.Common.Models;
using SIGH.Application.Interfaces.Repositories.Disciplinary;
using SIGH.Domain.Exceptions;

namespace SIGH.Application.Disciplinary.DisciplinaryCases.StartInvestigation;

public class StartInvestigationUseCase : IStartInvestigationUseCase
{
    private readonly IDisciplinaryCaseRepository _caseRepository;
    private readonly IApplicationDbContext _context;

    public StartInvestigationUseCase(
        IDisciplinaryCaseRepository caseRepository,
        IApplicationDbContext context)
    {
        _caseRepository = caseRepository;
        _context = context;
    }

    public async Task<Result<StartInvestigationResponse>> ExecuteAsync(StartInvestigationRequest request, CancellationToken cancellationToken = default)
    {
        var disciplinaryCase = await _caseRepository.GetByIdWithDetailsAsync(request.DisciplinaryCaseId, cancellationToken);
        if (disciplinaryCase == null)
        {
            return Result<StartInvestigationResponse>.Failure("Processo disciplinar não encontrado.");
        }

        try
        {
            disciplinaryCase.StartInvestigation();
            await _context.SaveChangesAsync(cancellationToken);

            var response = new StartInvestigationResponse(
                disciplinaryCase.Id,
                disciplinaryCase.Status);

            return Result<StartInvestigationResponse>.Ok(response);
        }
        catch (BusinessRuleValidationException ex)
        {
            return Result<StartInvestigationResponse>.Failure(ex.Message);
        }
    }
}

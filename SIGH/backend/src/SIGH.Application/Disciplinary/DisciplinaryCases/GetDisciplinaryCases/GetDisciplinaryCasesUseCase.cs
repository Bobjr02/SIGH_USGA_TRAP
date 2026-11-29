using SIGH.Application.Common.Models;
using SIGH.Application.Disciplinary.DTOs;
using SIGH.Application.Interfaces.Repositories.Disciplinary;

namespace SIGH.Application.Disciplinary.DisciplinaryCases.GetDisciplinaryCases;

public class GetDisciplinaryCasesUseCase : IGetDisciplinaryCasesUseCase
{
    private readonly IDisciplinaryCaseRepository _caseRepository;

    public GetDisciplinaryCasesUseCase(
        IDisciplinaryCaseRepository caseRepository)
    {
        _caseRepository = caseRepository;
    }

    public async Task<Result<PagedResult<DisciplinaryCaseSummaryDto>>> ExecuteAsync(GetDisciplinaryCasesQuery query, CancellationToken cancellationToken = default)
    {
        var pagedResult = await _caseRepository.GetPagedAsync(query, cancellationToken);
        return Result<PagedResult<DisciplinaryCaseSummaryDto>>.Ok(pagedResult);
    }
}

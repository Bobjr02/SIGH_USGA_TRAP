using SIGH.Application.Common.Models;
using SIGH.Application.Disciplinary.DTOs;
using SIGH.Application.Interfaces.Repositories.Disciplinary;

namespace SIGH.Application.Disciplinary.InfractionTypes.GetInfractionTypes;

public class GetInfractionTypesUseCase : IGetInfractionTypesUseCase
{
    private readonly IInfractionTypeRepository _infractionTypeRepository;

    public GetInfractionTypesUseCase(
        IInfractionTypeRepository infractionTypeRepository)
    {
        _infractionTypeRepository = infractionTypeRepository;
    }

    public async Task<Result<PagedResult<InfractionTypeDto>>> ExecuteAsync(GetInfractionTypesQuery query, CancellationToken cancellationToken = default)
    {
        var pagedResult = await _infractionTypeRepository.GetPagedAsync(query, cancellationToken);
        return Result<PagedResult<InfractionTypeDto>>.Ok(pagedResult);
    }
}

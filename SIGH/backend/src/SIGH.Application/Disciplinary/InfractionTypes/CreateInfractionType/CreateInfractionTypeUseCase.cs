using SIGH.Application.Common.Interfaces;
using SIGH.Application.Common.Models;
using SIGH.Application.Disciplinary.Common;
using SIGH.Application.Interfaces.Repositories.Disciplinary;
using SIGH.Domain.Disciplinary.Entities;

namespace SIGH.Application.Disciplinary.InfractionTypes.CreateInfractionType;

public class CreateInfractionTypeUseCase : ICreateInfractionTypeUseCase
{
    private readonly IApplicationDbContext _context;
    private readonly IInfractionTypeRepository _repository;

    public CreateInfractionTypeUseCase(
        IApplicationDbContext context,
        IInfractionTypeRepository repository)
    {
        _context = context;
        _repository = repository;
    }

    public async Task<Result<CreateInfractionTypeResponse>> ExecuteAsync(CreateInfractionTypeRequest request, CancellationToken cancellationToken = default)
    {
        var exists = await _repository.ExistsByCodeAsync(request.Code, cancellationToken);
        if (exists)
        {
            return Result<CreateInfractionTypeResponse>.Failure("Já existe um tipo de infração cadastrado com este código.", DisciplinaryErrors.DuplicateInfractionCode);
        }

        var infractionType = InfractionType.Create(
            code: request.Code,
            name: request.Name,
            defaultSeverity: request.DefaultSeverity,
            requiresFormalInvestigation: false,
            allowsTerminationRecommendation: false,
            description: request.Description,
            legalReference: request.LegalReference);

        await _repository.AddAsync(infractionType, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        var response = new CreateInfractionTypeResponse(
            infractionType.Id,
            infractionType.Code,
            infractionType.Name,
            infractionType.DefaultSeverity,
            infractionType.IsActive);

        return Result<CreateInfractionTypeResponse>.Ok(response, "Tipo de infração criado com sucesso.");
    }
}

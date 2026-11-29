using SIGH.Domain.Disciplinary.Entities;

namespace SIGH.Application.Interfaces.Repositories.Disciplinary;

/// <summary>
/// Acesso ao agregado DisciplinaryCase, que é a medida do fluxo de registro e aprovação (e o histórico importado).
/// </summary>
public interface IDisciplinaryCaseRepository
{
    Task<DisciplinaryCase?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(DisciplinaryCase disciplinaryCase, CancellationToken cancellationToken = default);
}

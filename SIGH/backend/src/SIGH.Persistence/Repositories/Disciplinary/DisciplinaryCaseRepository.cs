using Microsoft.EntityFrameworkCore;
using SIGH.Application.Interfaces.Repositories.Disciplinary;
using SIGH.Domain.Disciplinary.Entities;
using SIGH.Persistence.Context;

namespace SIGH.Persistence.Repositories.Disciplinary;

public class DisciplinaryCaseRepository : IDisciplinaryCaseRepository
{
    private readonly SighDbContext _context;
    private readonly SIGH.Application.Common.Authorization.IAccessScope? _scope;

    public DisciplinaryCaseRepository(SighDbContext context, SIGH.Application.Common.Authorization.IAccessScope? scope = null)
    {
        _context = context;
        _scope = scope;
    }

    /// <summary>
    /// Medidas ao alcance da requisição (empresa ativa e escopo por gerência). Numa escrita a empresa da requisição é
    /// a ativa: uma medida de outra empresa "não existe" (404). Sem usuário (workers), sem restrição.
    /// </summary>
    private async Task<IQueryable<DisciplinaryCase>> ReachableAsync(CancellationToken cancellationToken)
    {
        IQueryable<DisciplinaryCase> cases = _context.DisciplinaryCases;
        if (_scope is null || !_scope.AppliesToRequest)
            return cases;
        var filter = await _scope.GetFilterAsync(cancellationToken);
        return SIGH.Application.Common.Authorization.AccessScopeQueryExtensions.InScope(cases, _context.DisciplinaryCaseEmployees, _context.Employees, filter);
    }

    public async Task<DisciplinaryCase?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await (await ReachableAsync(cancellationToken))
            .AsSplitQuery()
            .Include(c => c.Occurrences)
            .Include(c => c.Employees)
            .Include(c => c.Evidences)
            .Include(c => c.Decisions)
            .Include(c => c.Measures)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task AddAsync(DisciplinaryCase disciplinaryCase, CancellationToken cancellationToken = default)
    {
        await _context.DisciplinaryCases.AddAsync(disciplinaryCase, cancellationToken);
    }
}

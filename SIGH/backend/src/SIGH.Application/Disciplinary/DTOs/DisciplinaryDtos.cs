using SIGH.Domain.Disciplinary.Enums;

namespace SIGH.Application.Disciplinary.DTOs;

public record InfractionTypeDto(
    Guid Id,
    string Code,
    string Name,
    InfractionSeverity DefaultSeverity,
    bool RequiresFormalInvestigation,
    bool AllowsTerminationRecommendation,
    string? Description,
    string? LegalReference,
    bool IsActive);

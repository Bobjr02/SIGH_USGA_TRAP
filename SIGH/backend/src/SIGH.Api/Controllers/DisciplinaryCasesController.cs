using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGH.Application.Audit;
using SIGH.Application.Common.Authorization;
using SIGH.Application.Common.Models;
using SIGH.Application.Disciplinary.Evidences;
using SIGH.Domain.Disciplinary.Enums;
using SIGH.Infrastructure.Authorization;

namespace SIGH.Api.Controllers;

/// <summary>
/// O que sobrou de /api/v1/disciplinary-cases depois da remoção do processo em etapas. A medida do fluxo de registro e
/// aprovação (/api/v1/disciplinary-records) é um DisciplinaryCase, e as telas da medida usam, pelo id dela:
/// - POST {id}/evidences: registra o anexo (metadados da evidência); o arquivo vai em
///   <see cref="DisciplinaryCaseEvidencesController"/>;
/// - GET {id}/audit-trail: a linha do tempo de auditoria da medida.
/// Os endereços ficam como estão para não mudar o front nem os registros já gravados.
/// </summary>
[ApiController]
[Route("api/v1/disciplinary-cases")]
[Tags("DisciplinaryCases")]
[Authorize]
public class DisciplinaryCasesController : BaseController
{
    /// <summary>Metadados de um anexo da medida. O ator vem do token, nunca do corpo.</summary>
    public record AddEvidenceHttpRequest(
        EvidenceType EvidenceType,
        string Title,
        DateTimeOffset CollectedAt,
        Guid? OccurrenceId = null,
        string? Description = null)
    {
        public AddEvidenceRequest ToApplicationRequest(Guid caseId, Guid actorUserId) =>
            new(caseId, EvidenceType, Title, actorUserId, CollectedAt, OccurrenceId, Description);
    }

    private readonly IAddEvidenceUseCase _addEvidenceUseCase;

    public DisciplinaryCasesController(IAddEvidenceUseCase addEvidenceUseCase)
    {
        _addEvidenceUseCase = addEvidenceUseCase;
    }

    /// <summary>
    /// Registrar um anexo (evidência) da medida
    /// </summary>
    /// <description>Registra os metadados do anexo; o arquivo é enviado depois em POST {id}/evidences/{evidenceId}/file.</description>
    [HttpPost("{id:guid}/evidences")]
    [CompanyRoute(CompanyRouteKind.Write)]
    [Permission(PermissionCodes.DisciplinaryEvidences.AddEvidence)]
    [Consumes("application/json")]
    [Produces("application/json")]
    [ProducesResponseType(typeof(Result<AddEvidenceResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<AddEvidenceResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<AddEvidenceResponse>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<Result<AddEvidenceResponse>>> AddEvidence(
        [FromRoute] Guid id,
        [FromBody] AddEvidenceHttpRequest request,
        CancellationToken cancellationToken)
    {
        // Escopo por gerência: fora dele a medida "não existe".
        var visibility = HttpContext?.RequestServices?.GetService<ICaseVisibility>();
        if (visibility is not null && !await visibility.IsVisibleAsync(id, cancellationToken))
            return NotFoundResult<AddEvidenceResponse>("Processo disciplinar não encontrado.");

        var result = await _addEvidenceUseCase.ExecuteAsync(request.ToApplicationRequest(id, GetUserId()), cancellationToken);
        if (result.Success)
            return Ok(result);
        return IsNotFound(result.ErrorCode, result.Message) ? NotFound(result) : BadRequest(result);
    }

    /// <summary>
    /// Linha do tempo de auditoria da medida e das suas subentidades (exige Audit.View).
    /// </summary>
    [HttpGet("{id:guid}/audit-trail")]
    [CompanyRoute(CompanyRouteKind.Read)]
    [Permission(PermissionCodes.Audit.View)]
    [ProducesResponseType(typeof(Result<PagedResult<AuditLogDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<PagedResult<AuditLogDto>>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<Result<PagedResult<AuditLogDto>>>> GetAuditTrail(
        [FromRoute] Guid id,
        [FromServices] IAuditLogQueryService auditQuery,
        [FromServices] ICaseVisibility visibility,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 100,
        CancellationToken cancellationToken = default)
    {
        if (!await visibility.IsVisibleAsync(id, cancellationToken))
            return NotFoundResult<PagedResult<AuditLogDto>>("Processo disciplinar não encontrado.");

        var trail = await auditQuery.GetDisciplinaryCaseTrailAsync(id, pageNumber, pageSize, cancellationToken);
        return trail is null
            ? NotFoundResult<PagedResult<AuditLogDto>>("Processo disciplinar não encontrado.")
            : OkResult(trail);
    }

    private static bool IsNotFound(string? errorCode, string? message) =>
        (!string.IsNullOrEmpty(errorCode) &&
         (errorCode.Equals("NotFound", StringComparison.OrdinalIgnoreCase) ||
          errorCode.EndsWith(".NotFound", StringComparison.OrdinalIgnoreCase))) ||
        (!string.IsNullOrEmpty(message) &&
         (message.Contains("não encontrado", StringComparison.OrdinalIgnoreCase) ||
          message.Contains("não encontrada", StringComparison.OrdinalIgnoreCase)));
}

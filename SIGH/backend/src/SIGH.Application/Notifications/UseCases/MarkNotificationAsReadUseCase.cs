namespace SIGH.Application.Notifications.UseCases;

using FluentValidation;
using SIGH.Application.Common.Models;
using SIGH.Application.Interfaces;
using SIGH.Application.Notifications.DTOs;

public class MarkNotificationAsReadCommand
{
    public Guid NotificationId { get; set; }
    public IReadOnlyCollection<Guid> CompanyIds { get; set; } = Array.Empty<Guid>();
    public Guid UserId { get; set; }
}

public interface IMarkNotificationAsReadUseCase
{
    Task<Result<NotificationDto>> ExecuteAsync(MarkNotificationAsReadCommand command, CancellationToken cancellationToken = default);
}

public class MarkNotificationAsReadCommandValidator : AbstractValidator<MarkNotificationAsReadCommand>
{
    public MarkNotificationAsReadCommandValidator()
    {
        RuleFor(x => x.NotificationId)
            .NotEmpty().WithMessage("NotificationId é obrigatório.");

        RuleFor(x => x.CompanyIds)
            .NotEmpty().WithMessage("Ao menos uma empresa é obrigatória.");

        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("UserId é obrigatório.");
    }
}

public class MarkNotificationAsReadUseCase : IMarkNotificationAsReadUseCase
{
    private readonly INotificationService _notificationService;

    public MarkNotificationAsReadUseCase(
        INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    public async Task<Result<NotificationDto>> ExecuteAsync(MarkNotificationAsReadCommand command, CancellationToken cancellationToken = default)
    {
        return await _notificationService.MarkAsReadAsync(command.NotificationId, command.CompanyIds, command.UserId, cancellationToken);
    }
}

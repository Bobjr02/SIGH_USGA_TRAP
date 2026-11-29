namespace SIGH.Application.Notifications.UseCases;

using FluentValidation;
using SIGH.Application.Common.Models;
using SIGH.Application.Interfaces;

public class MarkAllNotificationsAsReadCommand
{
    public IReadOnlyCollection<Guid> CompanyIds { get; set; } = Array.Empty<Guid>();
    public Guid UserId { get; set; }
}

public interface IMarkAllNotificationsAsReadUseCase
{
    Task<Result<int>> ExecuteAsync(MarkAllNotificationsAsReadCommand command, CancellationToken cancellationToken = default);
}

public class MarkAllNotificationsAsReadCommandValidator : AbstractValidator<MarkAllNotificationsAsReadCommand>
{
    public MarkAllNotificationsAsReadCommandValidator()
    {
        RuleFor(x => x.CompanyIds)
            .NotEmpty().WithMessage("Ao menos uma empresa é obrigatória.");

        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("UserId é obrigatório.");
    }
}

public class MarkAllNotificationsAsReadUseCase : IMarkAllNotificationsAsReadUseCase
{
    private readonly INotificationService _notificationService;

    public MarkAllNotificationsAsReadUseCase(
        INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    public async Task<Result<int>> ExecuteAsync(MarkAllNotificationsAsReadCommand command, CancellationToken cancellationToken = default)
    {
        return await _notificationService.MarkAllAsReadAsync(command.CompanyIds, command.UserId, cancellationToken);
    }
}

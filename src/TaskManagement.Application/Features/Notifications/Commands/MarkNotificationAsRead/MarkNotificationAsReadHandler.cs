using FluentValidation;
using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Application.Abstractions.Security;
using TaskManagement.Application.Common.Exceptions;

namespace TaskManagement.Application.Features.Notifications.Commands.MarkNotificationAsRead;

public class MarkNotificationAsReadHandler
{
    private readonly INotificationRepository _notificationRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<MarkNotificationAsReadCommand> _validator;

    public MarkNotificationAsReadHandler(
        INotificationRepository notificationRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        IValidator<MarkNotificationAsReadCommand> validator)
    {
        _notificationRepository = notificationRepository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _validator = validator;
    }

    public async Task Handle(MarkNotificationAsReadCommand command, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(command, cancellationToken);

        var notification = await _notificationRepository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Notificación no encontrada.");

        if (notification.UserId != _currentUser.UserId)
            throw new ForbiddenAccessException("Esta notificación no te pertenece.");

        if (notification.Read)
            return;

        notification.Read = true;
        _notificationRepository.Update(notification);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}

using FluentValidation;
using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Application.Abstractions.Security;
using TaskManagement.Application.Common.Exceptions;

namespace TaskManagement.Application.Features.Notifications.Queries.GetNotifications;

public class GetNotificationsHandler
{
    private const int PageSize = 20;

    private readonly INotificationRepository _notificationRepository;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<GetNotificationsQuery> _validator;

    public GetNotificationsHandler(
        INotificationRepository notificationRepository,
        ICurrentUserService currentUser,
        IValidator<GetNotificationsQuery> validator)
    {
        _notificationRepository = notificationRepository;
        _currentUser = currentUser;
        _validator = validator;
    }

    public async Task<NotificationListResult> Handle(GetNotificationsQuery query, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(query, cancellationToken);

        var userId = _currentUser.UserId;

        DateTime? cursorCreatedAt = null;
        if (query.NextCursorId.HasValue)
        {
            var cursor = await _notificationRepository.GetByIdAsync(query.NextCursorId.Value, cancellationToken)
                ?? throw new KeyNotFoundException("La notificación de referencia no existe.");

            if (cursor.UserId != userId)
                throw new ForbiddenAccessException("La notificación de referencia no te pertenece.");

            cursorCreatedAt = cursor.CreatedAt;
        }

        var notifications = await _notificationRepository.GetPagedByUserAsync(
            userId, query.NextCursorId, cursorCreatedAt, query.Read, PageSize + 1, cancellationToken);

        var hasMore = notifications.Count > PageSize;
        var page = notifications.Take(PageSize).ToList();

        var items = page
            .Select(n => new NotificationListItem(n.Id, n.Title, n.Message, n.Read, n.TaskId, n.ProjectId))
            .ToList();

        var nextCursorId = hasMore ? page[^1].Id : (int?)null;

        return new NotificationListResult(nextCursorId, hasMore, items);
    }
}

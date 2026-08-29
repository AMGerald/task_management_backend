namespace TaskManagement.Application.Features.Notifications.Queries.GetNotifications;

public record NotificationListResult(int? NextCursorId, bool HasMore, List<NotificationListItem> Notifications);

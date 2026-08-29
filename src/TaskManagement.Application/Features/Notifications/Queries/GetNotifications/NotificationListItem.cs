namespace TaskManagement.Application.Features.Notifications.Queries.GetNotifications;

public record NotificationListItem(int Id, string Title, string Message, bool Read, int? TaskId, int? ProjectId);

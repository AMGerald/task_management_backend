namespace TaskManagement.Application.Features.Notifications.Queries.GetNotifications;

public record GetNotificationsQuery(int? NextCursorId = null, bool? Read = null);

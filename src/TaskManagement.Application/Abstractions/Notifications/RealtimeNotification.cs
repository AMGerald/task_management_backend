namespace TaskManagement.Application.Abstractions.Notifications;

public record RealtimeNotification(int Id, string Title, string Message, int? TaskId, int? ProjectId, DateTime CreatedAt);

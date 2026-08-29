namespace TaskManagement.Application.Abstractions.Notifications;

public interface IRealtimeNotifier
{
    Task NotifyAsync(int userId, RealtimeNotification notification, CancellationToken cancellationToken = default);
}

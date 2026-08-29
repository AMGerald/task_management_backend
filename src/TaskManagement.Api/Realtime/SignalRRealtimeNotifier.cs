using Microsoft.AspNetCore.SignalR;
using TaskManagement.Api.Hubs;
using TaskManagement.Application.Abstractions.Notifications;

namespace TaskManagement.Api.Realtime;

public class SignalRRealtimeNotifier : IRealtimeNotifier
{
    private readonly IHubContext<NotificationsHub> _hubContext;

    public SignalRRealtimeNotifier(IHubContext<NotificationsHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public Task NotifyAsync(int userId, RealtimeNotification notification, CancellationToken cancellationToken = default)
        => _hubContext.Clients
            .User(userId.ToString())
            .SendAsync("ReceiveNotification", notification, cancellationToken);
}

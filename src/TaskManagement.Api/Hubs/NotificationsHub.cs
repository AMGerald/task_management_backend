using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace TaskManagement.Api.Hubs;

[Authorize]
public class NotificationsHub : Hub
{
}

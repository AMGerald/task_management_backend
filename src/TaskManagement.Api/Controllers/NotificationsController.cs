using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Application.Features.Notifications.Commands.MarkNotificationAsRead;
using TaskManagement.Application.Features.Notifications.Queries.GetNotifications;

namespace TaskManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NotificationsController : ControllerBase
{
    private readonly GetNotificationsHandler _getNotificationsHandler;
    private readonly MarkNotificationAsReadHandler _markNotificationAsReadHandler;

    public NotificationsController(GetNotificationsHandler getNotificationsHandler, MarkNotificationAsReadHandler markNotificationAsReadHandler)
    {
        _getNotificationsHandler = getNotificationsHandler;
        _markNotificationAsReadHandler = markNotificationAsReadHandler;
    }

    [HttpGet]
    public async Task<ActionResult<NotificationListResult>> GetAll(
        [FromQuery] int? nextCursorId,
        [FromQuery] bool? read,
        CancellationToken cancellationToken)
    {
        var query = new GetNotificationsQuery(nextCursorId, read);
        var result = await _getNotificationsHandler.Handle(query, cancellationToken);
        return Ok(result);
    }

    [HttpPatch("{id}/read")]
    public async Task<IActionResult> MarkAsRead(int id, CancellationToken cancellationToken)
    {
        await _markNotificationAsReadHandler.Handle(new MarkNotificationAsReadCommand(id), cancellationToken);
        return NoContent();
    }
}

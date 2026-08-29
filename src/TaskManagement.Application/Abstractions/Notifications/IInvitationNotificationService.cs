using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Abstractions.Notifications;

public interface IInvitationNotificationService
{
    Task NotifyInvitationCreatedAsync(UserInvitation invitation, Project project, string inviterName, CancellationToken cancellationToken = default);

    Task NotifyInvitationAcceptedAsync(UserInvitation invitation, Project project, CancellationToken cancellationToken = default);

    Task FlushPendingAsync(CancellationToken cancellationToken = default);
}

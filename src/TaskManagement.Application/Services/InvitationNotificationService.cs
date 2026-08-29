using TaskManagement.Application.Abstractions.Email;
using TaskManagement.Application.Abstractions.Notifications;
using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Services;

public class InvitationNotificationService : NotificationDispatcherBase, IInvitationNotificationService
{
    public InvitationNotificationService(
        INotificationRepository notificationRepository,
        IRealtimeNotifier realtimeNotifier,
        IEmailSender emailSender,
        IUserRepository userRepository)
        : base(notificationRepository, realtimeNotifier, emailSender, userRepository)
    {
    }

    public Task NotifyInvitationCreatedAsync(UserInvitation invitation, Project project, string inviterName, CancellationToken cancellationToken = default)
        => QueueAsync(
            invitation.UserInvitatedId,
            "Nueva invitación",
            $"{inviterName} te invitó a colaborar en el proyecto \"{project.Title}\".",
            task: null,
            project,
            sendEmail: true,
            cancellationToken);

    public Task NotifyInvitationAcceptedAsync(UserInvitation invitation, Project project, CancellationToken cancellationToken = default)
        => QueueAsync(
            invitation.UserCreatedId,
            "Invitación aceptada",
            $"Tu invitación al proyecto \"{project.Title}\" fue aceptada.",
            task: null,
            project,
            sendEmail: true,
            cancellationToken);
}

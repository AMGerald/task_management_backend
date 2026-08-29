using TaskManagement.Application.Abstractions.Email;
using TaskManagement.Application.Abstractions.Notifications;
using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Services;

public abstract class NotificationDispatcherBase
{
    private readonly INotificationRepository _notificationRepository;
    private readonly IRealtimeNotifier _realtimeNotifier;
    private readonly IEmailSender _emailSender;
    private readonly IUserRepository _userRepository;
    private readonly List<PendingNotification> _pending = new();

    protected NotificationDispatcherBase(
        INotificationRepository notificationRepository,
        IRealtimeNotifier realtimeNotifier,
        IEmailSender emailSender,
        IUserRepository userRepository)
    {
        _notificationRepository = notificationRepository;
        _realtimeNotifier = realtimeNotifier;
        _emailSender = emailSender;
        _userRepository = userRepository;
    }

    public async Task FlushPendingAsync(CancellationToken cancellationToken = default)
    {
        if (_pending.Count == 0)
            return;

        var toSend = _pending.ToList();
        _pending.Clear();

        foreach (var pending in toSend)
        {
            var payload = new RealtimeNotification(
                pending.Notification.Id,
                pending.Notification.Title,
                pending.Notification.Message,
                pending.Notification.TaskId,
                pending.Notification.ProjectId,
                pending.Notification.CreatedAt);

            await _realtimeNotifier.NotifyAsync(pending.UserId, payload, cancellationToken);

            if (!pending.SendEmail)
                continue;

            var user = await _userRepository.GetByIdAsync(pending.UserId, cancellationToken);
            if (user is null || string.IsNullOrEmpty(user.Email))
                continue;

            await _emailSender.EnqueueAsync(new EmailMessage(
                user.Email,
                pending.Notification.Title,
                $"<p>Hola {user.Name},</p><p>{pending.Notification.Message}</p>"),
                cancellationToken);
        }
    }

    protected async Task QueueAsync(
        int userId,
        string title,
        string message,
        TaskItem? task,
        Project? project,
        bool sendEmail,
        CancellationToken cancellationToken)
    {
        var notification = new Notification
        {
            Title = title,
            Message = message,
            Task = task,
            Project = project,
            UserId = userId,
            Read = false,
            CreatedAt = DateTime.UtcNow
        };

        await _notificationRepository.AddAsync(notification, cancellationToken);
        _pending.Add(new PendingNotification(userId, notification, sendEmail));
    }

    private record PendingNotification(int UserId, Notification Notification, bool SendEmail);
}

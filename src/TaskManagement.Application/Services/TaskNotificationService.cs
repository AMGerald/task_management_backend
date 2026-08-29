using TaskManagement.Application.Abstractions.Email;
using TaskManagement.Application.Abstractions.Notifications;
using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Services;

public class TaskNotificationService : NotificationDispatcherBase, ITaskNotificationService
{
    public TaskNotificationService(
        INotificationRepository notificationRepository,
        IRealtimeNotifier realtimeNotifier,
        IEmailSender emailSender,
        IUserRepository userRepository)
        : base(notificationRepository, realtimeNotifier, emailSender, userRepository)
    {
    }

    public Task NotifyTaskAssignedAsync(TaskItem task, CancellationToken cancellationToken = default)
        => QueueAsync(task.UserAssignedId, "Nueva tarea asignada", $"Se te asignó la tarea \"{task.Name}\".", task, project: null, sendEmail: true, cancellationToken);

    public Task NotifyTaskUpdatedAsync(TaskItem task, CancellationToken cancellationToken = default)
        => QueueAsync(task.UserAssignedId, "Tarea actualizada", $"La tarea \"{task.Name}\" que tienes asignada fue modificada.", task, project: null, sendEmail: false, cancellationToken);

    public Task NotifyStatusChangedAsync(TaskItem task, int changedByUserId, CancellationToken cancellationToken = default)
    {
        if (changedByUserId != task.UserAssignedId || task.UserAssignedId == task.CreatedById)
            return Task.CompletedTask;

        return QueueAsync(task.CreatedById, "Estado de tarea actualizado", $"El usuario asignado cambió el estado de la tarea \"{task.Name}\" a {task.Status}.", task, project: null, sendEmail: false, cancellationToken);
    }

    public Task NotifyTaskDueSoonAsync(TaskItem task, CancellationToken cancellationToken = default)
        => QueueAsync(task.UserAssignedId, "Tarea por vencer", $"La tarea \"{task.Name}\" vence pronto.", task, project: null, sendEmail: true, cancellationToken);
}

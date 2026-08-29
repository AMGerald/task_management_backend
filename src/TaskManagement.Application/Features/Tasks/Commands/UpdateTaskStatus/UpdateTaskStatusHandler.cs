using FluentValidation;
using FluentValidation.Results;
using TaskManagement.Application.Abstractions.Notifications;
using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Application.Abstractions.Security;
using TaskManagement.Application.Common.Exceptions;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Features.Tasks.Commands.UpdateTaskStatus;

public class UpdateTaskStatusHandler
{
    private readonly ITaskItemRepository _taskItemRepository;
    private readonly IProjectAccessService _projectAccessService;
    private readonly ITaskNotificationService _taskNotificationService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<UpdateTaskStatusCommand> _validator;

    public UpdateTaskStatusHandler(
        ITaskItemRepository taskItemRepository,
        IProjectAccessService projectAccessService,
        ITaskNotificationService taskNotificationService,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        IValidator<UpdateTaskStatusCommand> validator)
    {
        _taskItemRepository = taskItemRepository;
        _projectAccessService = projectAccessService;
        _taskNotificationService = taskNotificationService;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _validator = validator;
    }

    public async Task<UpdateTaskStatusResult> Handle(UpdateTaskStatusCommand command, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(command, cancellationToken);

        var task = await _taskItemRepository.GetDetailByIdAsync(command.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Tarea no encontrada.");

        var canManage = await _projectAccessService.CanManageTasksAsync(task.Project, _currentUser.UserId, cancellationToken);
        var isAssignedUser = task.UserAssignedId == _currentUser.UserId;

        if (!canManage && !isAssignedUser)
            throw new ForbiddenAccessException("No tienes permisos para actualizar el estado de esta tarea.");

        if (task.Status == command.Status)
            throw new ValidationException(new[]
            {
                new ValidationFailure(nameof(command.Status), "La tarea ya se encuentra en ese estado.")
            });

        if (command.Status == TaskItemStatus.Completado)
        {
            task.DateCompleted = DateTime.UtcNow;
            task.IsLapsed = false;
        }
        else if (task.Status == TaskItemStatus.Completado)
        {
            task.DateCompleted = null;
        }

        task.Status = command.Status;

        _taskItemRepository.Update(task);
        await _taskNotificationService.NotifyStatusChangedAsync(task, _currentUser.UserId, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await _taskNotificationService.FlushPendingAsync(cancellationToken);

        return new UpdateTaskStatusResult(task.Id, task.Status, task.DateCompleted);
    }
}

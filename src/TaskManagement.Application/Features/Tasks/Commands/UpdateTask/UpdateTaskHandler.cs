using FluentValidation;
using TaskManagement.Application.Abstractions.Notifications;
using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Application.Abstractions.Security;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Features.Tasks.Commands.UpdateTask;

public class UpdateTaskHandler
{
    private readonly ITaskItemRepository _taskItemRepository;
    private readonly IUserRepository _userRepository;
    private readonly IProjectAccessService _projectAccessService;
    private readonly ITaskNotificationService _taskNotificationService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<UpdateTaskCommand> _validator;

    public UpdateTaskHandler(
        ITaskItemRepository taskItemRepository,
        IUserRepository userRepository,
        IProjectAccessService projectAccessService,
        ITaskNotificationService taskNotificationService,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        IValidator<UpdateTaskCommand> validator)
    {
        _taskItemRepository = taskItemRepository;
        _userRepository = userRepository;
        _projectAccessService = projectAccessService;
        _taskNotificationService = taskNotificationService;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _validator = validator;
    }

    public async Task<UpdateTaskResult> Handle(UpdateTaskCommand command, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(command, cancellationToken);

        var task = await _taskItemRepository.GetDetailByIdAsync(command.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Tarea no encontrada.");

        await _projectAccessService.EnsureCanManageTasksAsync(task.Project, _currentUser.UserId, cancellationToken);

        var previousUserAssignedId = task.UserAssignedId;
        var previousEndDate = task.EndDate;

        var effectiveStartDate = command.StartDate ?? task.StartDate;
        var effectiveEndDate = command.EndDate ?? task.EndDate;

        if (effectiveEndDate <= effectiveStartDate)
            throw new InvalidOperationException("La fecha de fin debe ser posterior a la fecha de inicio.");

        if (command.UserAssignedId.HasValue)
        {
            var assignedUser = await _userRepository.GetByIdAsync(command.UserAssignedId.Value, cancellationToken)
                ?? throw new KeyNotFoundException("Usuario asignado no encontrado.");

            var isAssignedMember = await _projectAccessService.IsMemberAsync(task.Project, assignedUser.Id, cancellationToken);
            if (!isAssignedMember)
                throw new InvalidOperationException("El usuario asignado no pertenece a este proyecto.");

            task.UserAssignedId = assignedUser.Id;
        }

        task.Name = command.Name;
        task.Description = command.Description;
        task.StartDate = effectiveStartDate;
        task.EndDate = effectiveEndDate;

        if (effectiveEndDate != previousEndDate)
        {
            task.DueSoonNotifiedAt = null;
            task.IsLapsed = task.Status != TaskItemStatus.Completado && effectiveEndDate <= DateTime.UtcNow;
        }

        _taskItemRepository.Update(task);

        if (task.UserAssignedId != previousUserAssignedId)
            await _taskNotificationService.NotifyTaskAssignedAsync(task, cancellationToken);
        else
            await _taskNotificationService.NotifyTaskUpdatedAsync(task, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await _taskNotificationService.FlushPendingAsync(cancellationToken);

        return new UpdateTaskResult(
            task.Id,
            task.Name,
            task.Description,
            task.StartDate,
            task.EndDate,
            task.CreatedAt,
            task.Status,
            task.ProjectId,
            task.UserAssignedId,
            task.CreatedById,
            task.Attachments.Select(a => new AttachmentResult(a.Id, a.Path, a.Type, a.OriginalFileName)).ToList());
    }
}

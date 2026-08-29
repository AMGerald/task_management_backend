using FluentValidation;
using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Application.Abstractions.Security;

namespace TaskManagement.Application.Features.Tasks.Queries.GetTaskById;

public class GetTaskByIdHandler
{
    private readonly ITaskItemRepository _taskItemRepository;
    private readonly IProjectAccessService _projectAccessService;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<GetTaskByIdQuery> _validator;

    public GetTaskByIdHandler(
        ITaskItemRepository taskItemRepository,
        IProjectAccessService projectAccessService,
        ICurrentUserService currentUser,
        IValidator<GetTaskByIdQuery> validator)
    {
        _taskItemRepository = taskItemRepository;
        _projectAccessService = projectAccessService;
        _currentUser = currentUser;
        _validator = validator;
    }

    public async Task<TaskDetailResult> Handle(GetTaskByIdQuery query, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(query, cancellationToken);

        var task = await _taskItemRepository.GetDetailByIdAsync(query.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Tarea no encontrada.");

        await _projectAccessService.EnsureMemberAsync(task.Project, _currentUser.UserId, cancellationToken);

        return new TaskDetailResult(
            task.Id,
            task.Name,
            task.Description,
            task.StartDate,
            task.EndDate,
            task.Status,
            task.IsLapsed,
            task.UserAssignedId,
            task.UserAssigned.Name,
            task.Attachments.Select(a => new TaskAttachmentItem(a.Id, a.Path, a.Type, a.OriginalFileName)).ToList());
    }
}

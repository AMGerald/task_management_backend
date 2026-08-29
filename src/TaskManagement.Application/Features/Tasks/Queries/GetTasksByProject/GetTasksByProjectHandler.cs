using FluentValidation;
using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Application.Abstractions.Security;
using TaskManagement.Application.Common;

namespace TaskManagement.Application.Features.Tasks.Queries.GetTasksByProject;

public class GetTasksByProjectHandler
{
    private readonly IProjectRepository _projectRepository;
    private readonly IUserRepository _userRepository;
    private readonly ITaskItemRepository _taskItemRepository;
    private readonly IProjectAccessService _projectAccessService;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<GetTasksByProjectQuery> _validator;

    public GetTasksByProjectHandler(
        IProjectRepository projectRepository,
        IUserRepository userRepository,
        ITaskItemRepository taskItemRepository,
        IProjectAccessService projectAccessService,
        ICurrentUserService currentUser,
        IValidator<GetTasksByProjectQuery> validator)
    {
        _projectRepository = projectRepository;
        _userRepository = userRepository;
        _taskItemRepository = taskItemRepository;
        _projectAccessService = projectAccessService;
        _currentUser = currentUser;
        _validator = validator;
    }

    public async Task<PagedResult<TaskListItem>> Handle(GetTasksByProjectQuery query, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(query, cancellationToken);

        var project = await _projectRepository.GetByIdAsync(query.ProjectId, cancellationToken)
            ?? throw new KeyNotFoundException("Proyecto no encontrado.");

        await _projectAccessService.EnsureMemberAsync(project, _currentUser.UserId, cancellationToken);

        if (query.UserAssignedId.HasValue)
        {
            var assignedUser = await _userRepository.GetByIdAsync(query.UserAssignedId.Value, cancellationToken)
                ?? throw new KeyNotFoundException("Usuario asignado no encontrado.");

            var isAssignedMember = await _projectAccessService.IsMemberAsync(project, assignedUser.Id, cancellationToken);
            if (!isAssignedMember)
                throw new InvalidOperationException("El usuario indicado no pertenece a este proyecto.");
        }

        var (tasks, totalCount) = await _taskItemRepository.GetPagedByProjectAsync(
            project.Id, query.Page, query.Limit, query.UserAssignedId, query.Status, query.IsLapsed, cancellationToken);

        var items = tasks
            .Select(t => new TaskListItem(
                t.Id, t.Name, t.Description, t.StartDate, t.EndDate, t.Status, t.IsLapsed,
                t.UserAssigned.Name, t.Attachments.Count))
            .ToList();

        return new PagedResult<TaskListItem>(items, query.Page, query.Limit, totalCount);
    }
}

using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Application.Abstractions.Security;
using TaskManagement.Application.Common.Exceptions;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Services;

public class ProjectAccessService : IProjectAccessService
{
    private readonly IUserProjectRepository _userProjectRepository;

    public ProjectAccessService(IUserProjectRepository userProjectRepository)
    {
        _userProjectRepository = userProjectRepository;
    }

    public async Task<bool> IsMemberAsync(Project project, int userId, CancellationToken cancellationToken = default)
    {
        if (project.CreatedById == userId)
            return true;

        var membership = await _userProjectRepository.GetAsync(project.Id, userId, cancellationToken);
        return membership is not null;
    }

    public async Task EnsureMemberAsync(Project project, int userId, CancellationToken cancellationToken = default)
    {
        if (!await IsMemberAsync(project, userId, cancellationToken))
            throw new ForbiddenAccessException("No tienes acceso a este proyecto.");
    }

    public async Task<bool> CanManageTasksAsync(Project project, int userId, CancellationToken cancellationToken = default)
    {
        if (project.CreatedById == userId)
            return true;

        var membership = await _userProjectRepository.GetAsync(project.Id, userId, cancellationToken);
        return membership is not null && membership.CanCreateTasks;
    }

    public async Task EnsureCanManageTasksAsync(Project project, int userId, CancellationToken cancellationToken = default)
    {
        if (!await CanManageTasksAsync(project, userId, cancellationToken))
            throw new ForbiddenAccessException("No tienes permisos para gestionar tareas en este proyecto.");
    }
}

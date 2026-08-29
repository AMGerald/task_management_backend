using FluentValidation;
using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Application.Abstractions.Security;

namespace TaskManagement.Application.Features.Projects.Queries.GetProjectById;

public class GetProjectByIdHandler
{
    private readonly IProjectRepository _projectRepository;
    private readonly IProjectAccessService _projectAccessService;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<GetProjectByIdQuery> _validator;

    public GetProjectByIdHandler(
        IProjectRepository projectRepository,
        IProjectAccessService projectAccessService,
        ICurrentUserService currentUser,
        IValidator<GetProjectByIdQuery> validator)
    {
        _projectRepository = projectRepository;
        _projectAccessService = projectAccessService;
        _currentUser = currentUser;
        _validator = validator;
    }

    public async Task<ProjectDetailResult> Handle(GetProjectByIdQuery query, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(query, cancellationToken);

        var project = await _projectRepository.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Proyecto no encontrado.");

        await _projectAccessService.EnsureMemberAsync(project, _currentUser.UserId, cancellationToken);

        return new ProjectDetailResult(project.Id, project.Title, project.Description, project.Type, project.CreatedById);
    }
}

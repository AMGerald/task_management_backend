using System.Linq;
using FluentValidation;
using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Application.Abstractions.Security;
using TaskManagement.Application.Common;

namespace TaskManagement.Application.Features.Projects.Queries.GetProjects;

public class GetProjectsHandler
{
    private readonly IProjectRepository _projectRepository;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<GetProjectsQuery> _validator;

    public GetProjectsHandler(
        IProjectRepository projectRepository,
        ICurrentUserService currentUser,
        IValidator<GetProjectsQuery> validator)
    {
        _projectRepository = projectRepository;
        _currentUser = currentUser;
        _validator = validator;
    }

    public async Task<PagedResult<ProjectListItem>> Handle(GetProjectsQuery query, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(query, cancellationToken);

        var (projects, totalCount) = await _projectRepository.GetPagedAsync(
            _currentUser.UserId, query.Owner, query.Page, query.Limit, cancellationToken);

        var items = projects
            .Select(p => new ProjectListItem(p.Id, p.Title, p.Description, p.Type, p.CreatedById))
            .ToList();

        return new PagedResult<ProjectListItem>(items, query.Page, query.Limit, totalCount);
    }
}

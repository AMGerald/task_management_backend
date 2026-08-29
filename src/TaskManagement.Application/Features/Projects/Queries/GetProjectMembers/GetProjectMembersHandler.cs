using System.Linq;
using FluentValidation;
using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Application.Abstractions.Security;

namespace TaskManagement.Application.Features.Projects.Queries.GetProjectMembers;

public class GetProjectMembersHandler
{
    private readonly IProjectRepository _projectRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUserProjectRepository _userProjectRepository;
    private readonly IProjectAccessService _projectAccessService;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<GetProjectMembersQuery> _validator;

    public GetProjectMembersHandler(
        IProjectRepository projectRepository,
        IUserRepository userRepository,
        IUserProjectRepository userProjectRepository,
        IProjectAccessService projectAccessService,
        ICurrentUserService currentUser,
        IValidator<GetProjectMembersQuery> validator)
    {
        _projectRepository = projectRepository;
        _userRepository = userRepository;
        _userProjectRepository = userProjectRepository;
        _projectAccessService = projectAccessService;
        _currentUser = currentUser;
        _validator = validator;
    }

    public async Task<List<ProjectMemberItem>> Handle(GetProjectMembersQuery query, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(query, cancellationToken);

        var project = await _projectRepository.GetByIdAsync(query.ProjectId, cancellationToken)
            ?? throw new KeyNotFoundException("Proyecto no encontrado.");

        await _projectAccessService.EnsureMemberAsync(project, _currentUser.UserId, cancellationToken);

        var members = new List<ProjectMemberItem>();

        var owner = await _userRepository.GetByIdAsync(project.CreatedById, cancellationToken);
        if (owner is not null)
            members.Add(new ProjectMemberItem(owner.Id, owner.Username, owner.Name, owner.LastName, owner.Email, IsOwner: true));

        var memberships = await _userProjectRepository.GetByProjectIdAsync(project.Id, cancellationToken);
        members.AddRange(memberships.Select(m =>
            new ProjectMemberItem(m.User.Id, m.User.Username, m.User.Name, m.User.LastName, m.User.Email, IsOwner: false)));

        return members;
    }
}

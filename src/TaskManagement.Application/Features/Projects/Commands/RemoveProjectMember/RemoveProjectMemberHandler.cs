using FluentValidation;
using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Application.Abstractions.Security;
using TaskManagement.Application.Common.Exceptions;

namespace TaskManagement.Application.Features.Projects.Commands.RemoveProjectMember;

public class RemoveProjectMemberHandler
{
    private readonly IProjectRepository _projectRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUserProjectRepository _userProjectRepository;
    private readonly IUserInvitationRepository _userInvitationRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<RemoveProjectMemberCommand> _validator;

    public RemoveProjectMemberHandler(
        IProjectRepository projectRepository,
        IUserRepository userRepository,
        IUserProjectRepository userProjectRepository,
        IUserInvitationRepository userInvitationRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        IValidator<RemoveProjectMemberCommand> validator)
    {
        _projectRepository = projectRepository;
        _userRepository = userRepository;
        _userProjectRepository = userProjectRepository;
        _userInvitationRepository = userInvitationRepository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _validator = validator;
    }

    public async Task Handle(RemoveProjectMemberCommand command, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(command, cancellationToken);

        var project = await _projectRepository.GetByIdAsync(command.ProjectId, cancellationToken)
            ?? throw new KeyNotFoundException("Proyecto no encontrado.");

        if (project.CreatedById != _currentUser.UserId)
            throw new ForbiddenAccessException("No tienes permisos para eliminar usuarios de este proyecto.");

        var user = await _userRepository.GetByIdAsync(command.UserId, cancellationToken)
            ?? throw new KeyNotFoundException("Usuario no encontrado.");

        if (user.Id == project.CreatedById)
            throw new InvalidOperationException("No puedes eliminar al dueño del proyecto.");

        var membership = await _userProjectRepository.GetAsync(project.Id, user.Id, cancellationToken);
        if (membership is not null)
            _userProjectRepository.Remove(membership);

        var invitations = await _userInvitationRepository.GetAllForUserInProjectAsync(project.Id, user.Id, cancellationToken);
        foreach (var invitation in invitations)
            _userInvitationRepository.Remove(invitation);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}

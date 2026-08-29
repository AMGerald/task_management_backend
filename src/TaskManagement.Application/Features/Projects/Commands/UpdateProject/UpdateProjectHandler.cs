using FluentValidation;
using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Application.Abstractions.Security;
using TaskManagement.Application.Common.Exceptions;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Features.Projects.Commands.UpdateProject;

public class UpdateProjectHandler
{
    private readonly IProjectRepository _projectRepository;
    private readonly IUserInvitationRepository _userInvitationRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<UpdateProjectCommand> _validator;

    public UpdateProjectHandler(
        IProjectRepository projectRepository,
        IUserInvitationRepository userInvitationRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        IValidator<UpdateProjectCommand> validator)
    {
        _projectRepository = projectRepository;
        _userInvitationRepository = userInvitationRepository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _validator = validator;
    }

    public async Task<UpdateProjectResult> Handle(UpdateProjectCommand command, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(command, cancellationToken);

        var project = await _projectRepository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Proyecto no encontrado.");

        if (project.CreatedById != _currentUser.UserId)
            throw new ForbiddenAccessException("No tienes permisos para modificar este proyecto.");

        if (project.Type == ProjectType.Compartido && command.Type == ProjectType.Personal)
        {
            var hasActiveInvitations = await _userInvitationRepository.HasActiveInvitationsAsync(project.Id, cancellationToken);
            if (hasActiveInvitations)
                throw new InvalidOperationException("No se puede cambiar el proyecto a personal mientras existan invitaciones pendientes o aceptadas.");
        }

        project.Title = command.Title;
        project.Description = command.Description;
        project.Type = command.Type;

        _projectRepository.Update(project);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new UpdateProjectResult(project.Id, project.Title, project.Description, project.Type, project.CreatedById);
    }
}

using FluentValidation;
using TaskManagement.Application.Abstractions.Notifications;
using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Application.Abstractions.Security;
using TaskManagement.Application.Common.Exceptions;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Features.Projects.Commands.RespondInvitation;

public class RespondInvitationHandler
{
    private readonly IUserInvitationRepository _userInvitationRepository;
    private readonly IUserProjectRepository _userProjectRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly IInvitationNotificationService _invitationNotificationService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<RespondInvitationCommand> _validator;

    public RespondInvitationHandler(
        IUserInvitationRepository userInvitationRepository,
        IUserProjectRepository userProjectRepository,
        IProjectRepository projectRepository,
        IInvitationNotificationService invitationNotificationService,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        IValidator<RespondInvitationCommand> validator)
    {
        _userInvitationRepository = userInvitationRepository;
        _userProjectRepository = userProjectRepository;
        _projectRepository = projectRepository;
        _invitationNotificationService = invitationNotificationService;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _validator = validator;
    }

    public async Task<RespondInvitationResult> Handle(RespondInvitationCommand command, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(command, cancellationToken);

        var invitation = await _userInvitationRepository.GetByIdAsync(command.InvitationId, cancellationToken)
            ?? throw new KeyNotFoundException("Invitación no encontrada.");

        if (invitation.UserInvitatedId != _currentUser.UserId)
            throw new ForbiddenAccessException("No tienes permisos para responder esta invitación.");

        if (invitation.Status != InvitationStatus.Pendiente)
            throw new InvalidOperationException("Esta invitación ya fue respondida.");

        invitation.Status = command.Response ? InvitationStatus.Aceptada : InvitationStatus.Rechazada;
        _userInvitationRepository.Update(invitation);

        if (command.Response)
        {
            var userProject = new UserProject
            {
                ProjectId = invitation.ProjectId,
                UserId = invitation.UserInvitatedId,
                CanCreateTasks = false
            };

            await _userProjectRepository.AddAsync(userProject, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (command.Response)
        {
            var project = await _projectRepository.GetByIdAsync(invitation.ProjectId, cancellationToken);
            if (project is not null)
            {
                await _invitationNotificationService.NotifyInvitationAcceptedAsync(invitation, project, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                await _invitationNotificationService.FlushPendingAsync(cancellationToken);
            }
        }

        return new RespondInvitationResult(invitation.Id, invitation.ProjectId, invitation.Status);
    }
}

using FluentValidation;
using TaskManagement.Application.Abstractions.Notifications;
using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Application.Abstractions.Security;
using TaskManagement.Application.Common.Exceptions;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Features.Projects.Commands.CreateInvitation;

public class CreateInvitationHandler
{
    private readonly IProjectRepository _projectRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUserProjectRepository _userProjectRepository;
    private readonly IUserInvitationRepository _userInvitationRepository;
    private readonly IInvitationNotificationService _invitationNotificationService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<CreateInvitationCommand> _validator;

    public CreateInvitationHandler(
        IProjectRepository projectRepository,
        IUserRepository userRepository,
        IUserProjectRepository userProjectRepository,
        IUserInvitationRepository userInvitationRepository,
        IInvitationNotificationService invitationNotificationService,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        IValidator<CreateInvitationCommand> validator)
    {
        _projectRepository = projectRepository;
        _userRepository = userRepository;
        _userProjectRepository = userProjectRepository;
        _userInvitationRepository = userInvitationRepository;
        _invitationNotificationService = invitationNotificationService;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _validator = validator;
    }

    public async Task<CreateInvitationResult> Handle(CreateInvitationCommand command, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(command, cancellationToken);

        var project = await _projectRepository.GetByIdAsync(command.ProjectId, cancellationToken)
            ?? throw new KeyNotFoundException("Proyecto no encontrado.");

        if (project.CreatedById != _currentUser.UserId)
            throw new ForbiddenAccessException("No tienes permisos para invitar a este proyecto.");

        if (project.Type == ProjectType.Personal)
            throw new InvalidOperationException("No se pueden crear invitaciones para proyectos personales.");

        var invitedUser = await _userRepository.GetByEmailAsync(command.EmailUserInvitated, cancellationToken)
            ?? throw new KeyNotFoundException("Usuario no encontrado.");

        if (invitedUser.Id == _currentUser.UserId)
            throw new InvalidOperationException("No puedes invitarte a ti mismo.");

        var existingMembership = await _userProjectRepository.GetAsync(project.Id, invitedUser.Id, cancellationToken);
        if (existingMembership is not null)
            throw new InvalidOperationException("El usuario ya es miembro de este proyecto.");

        var existingInvitation = await _userInvitationRepository.GetPendingAsync(project.Id, invitedUser.Id, cancellationToken);
        if (existingInvitation is not null)
            throw new InvalidOperationException("Ya existe una invitación pendiente para este usuario en este proyecto.");

        var invitation = new UserInvitation
        {
            ProjectId = project.Id,
            UserInvitatedId = invitedUser.Id,
            UserCreatedId = _currentUser.UserId,
            Status = InvitationStatus.Pendiente,
            CreatedAt = DateTime.UtcNow
        };

        await _userInvitationRepository.AddAsync(invitation, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var inviter = await _userRepository.GetByIdAsync(_currentUser.UserId, cancellationToken);
        var inviterName = inviter is not null ? $"{inviter.Name} {inviter.LastName}".Trim() : "Un usuario";

        await _invitationNotificationService.NotifyInvitationCreatedAsync(invitation, project, inviterName, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await _invitationNotificationService.FlushPendingAsync(cancellationToken);

        return new CreateInvitationResult(
            invitation.Id,
            project.Id,
            project.Title,
            invitedUser.Id,
            invitedUser.Email,
            invitation.Status,
            invitation.CreatedAt);
    }
}

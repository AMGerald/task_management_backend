using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Features.Projects.Commands.CreateInvitation;

public record CreateInvitationResult(
    int Id,
    int ProjectId,
    string ProjectTitle,
    int UserInvitatedId,
    string UserInvitatedEmail,
    InvitationStatus Status,
    DateTime CreatedAt);

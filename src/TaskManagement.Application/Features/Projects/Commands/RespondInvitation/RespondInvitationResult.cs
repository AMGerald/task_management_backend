using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Features.Projects.Commands.RespondInvitation;

public record RespondInvitationResult(int Id, int ProjectId, InvitationStatus Status);

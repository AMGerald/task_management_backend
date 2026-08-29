using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Features.Projects.Queries.GetInvitationsReceived;

public record InvitationReceivedItem(
    int Id,
    int ProjectId,
    string ProjectTitle,
    int UserCreatedId,
    string UserCreatedUsername,
    InvitationStatus Status,
    DateTime CreatedAt);

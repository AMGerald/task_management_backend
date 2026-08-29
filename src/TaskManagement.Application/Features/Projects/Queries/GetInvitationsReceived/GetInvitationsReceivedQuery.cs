using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Features.Projects.Queries.GetInvitationsReceived;

public record GetInvitationsReceivedQuery(int Page = 1, int Limit = 10, InvitationStatus? Status = null);

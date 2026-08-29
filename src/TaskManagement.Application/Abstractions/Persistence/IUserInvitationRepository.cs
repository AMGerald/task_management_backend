using System;
using System.Collections.Generic;
using System.Text;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Abstractions.Persistence;

public interface IUserInvitationRepository : IRepository<UserInvitation>
{
    Task<UserInvitation?> GetPendingAsync(int projectId, int userInvitatedId, CancellationToken cancellationToken = default);

    Task<(List<UserInvitation> Invitations, int TotalCount)> GetReceivedPagedAsync(
        int userInvitatedId,
        int page,
        int limit,
        InvitationStatus? status,
        CancellationToken cancellationToken = default);

    Task<bool> HasActiveInvitationsAsync(int projectId, CancellationToken cancellationToken = default);

    Task<List<UserInvitation>> GetAllForUserInProjectAsync(int projectId, int userInvitatedId, CancellationToken cancellationToken = default);
}

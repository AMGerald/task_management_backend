using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Infrastructure.Persistence.Repositories;

public class UserInvitationRepository : Repository<UserInvitation>, IUserInvitationRepository
{
    public UserInvitationRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<UserInvitation?> GetPendingAsync(int projectId, int userInvitatedId, CancellationToken cancellationToken = default)
        => await Context.Set<UserInvitation>()
            .FirstOrDefaultAsync(ui =>
                ui.ProjectId == projectId &&
                ui.UserInvitatedId == userInvitatedId &&
                ui.Status == InvitationStatus.Pendiente,
                cancellationToken);

    public async Task<(List<UserInvitation> Invitations, int TotalCount)> GetReceivedPagedAsync(
        int userInvitatedId,
        int page,
        int limit,
        InvitationStatus? status,
        CancellationToken cancellationToken = default)
    {
        var query = Context.Set<UserInvitation>()
            .Where(ui => ui.UserInvitatedId == userInvitatedId);

        if (status.HasValue)
            query = query.Where(ui => ui.Status == status.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        var invitations = await query
            .Include(ui => ui.Project)
            .Include(ui => ui.UserCreated)
            .OrderByDescending(ui => ui.CreatedAt)
            .Skip((page - 1) * limit)
            .Take(limit)
            .ToListAsync(cancellationToken);

        return (invitations, totalCount);
    }

    public async Task<bool> HasActiveInvitationsAsync(int projectId, CancellationToken cancellationToken = default)
        => await Context.Set<UserInvitation>()
            .AnyAsync(ui =>
                ui.ProjectId == projectId &&
                (ui.Status == InvitationStatus.Pendiente || ui.Status == InvitationStatus.Aceptada),
                cancellationToken);

    public async Task<List<UserInvitation>> GetAllForUserInProjectAsync(int projectId, int userInvitatedId, CancellationToken cancellationToken = default)
        => await Context.Set<UserInvitation>()
            .Where(ui => ui.ProjectId == projectId && ui.UserInvitatedId == userInvitatedId)
            .ToListAsync(cancellationToken);
}

using System.Linq;
using FluentValidation;
using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Application.Abstractions.Security;
using TaskManagement.Application.Common;

namespace TaskManagement.Application.Features.Projects.Queries.GetInvitationsReceived;

public class GetInvitationsReceivedHandler
{
    private readonly IUserInvitationRepository _userInvitationRepository;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<GetInvitationsReceivedQuery> _validator;

    public GetInvitationsReceivedHandler(
        IUserInvitationRepository userInvitationRepository,
        ICurrentUserService currentUser,
        IValidator<GetInvitationsReceivedQuery> validator)
    {
        _userInvitationRepository = userInvitationRepository;
        _currentUser = currentUser;
        _validator = validator;
    }

    public async Task<PagedResult<InvitationReceivedItem>> Handle(GetInvitationsReceivedQuery query, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(query, cancellationToken);

        var (invitations, totalCount) = await _userInvitationRepository.GetReceivedPagedAsync(
            _currentUser.UserId, query.Page, query.Limit, query.Status, cancellationToken);

        var items = invitations
            .Select(ui => new InvitationReceivedItem(
                ui.Id,
                ui.ProjectId,
                ui.Project.Title,
                ui.UserCreatedId,
                ui.UserCreated.Username,
                ui.Status,
                ui.CreatedAt))
            .ToList();

        return new PagedResult<InvitationReceivedItem>(items, query.Page, query.Limit, totalCount);
    }
}

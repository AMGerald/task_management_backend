using FluentValidation;

namespace TaskManagement.Application.Features.Projects.Queries.GetInvitationsReceived;

public class GetInvitationsReceivedValidator : AbstractValidator<GetInvitationsReceivedQuery>
{
    public GetInvitationsReceivedValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.Limit).InclusiveBetween(1, 100);
        RuleFor(x => x.Status).IsInEnum().When(x => x.Status.HasValue);
    }
}

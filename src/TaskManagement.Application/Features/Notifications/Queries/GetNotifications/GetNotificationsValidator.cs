using FluentValidation;

namespace TaskManagement.Application.Features.Notifications.Queries.GetNotifications;

public class GetNotificationsValidator : AbstractValidator<GetNotificationsQuery>
{
    public GetNotificationsValidator()
    {
        RuleFor(x => x.NextCursorId).GreaterThan(0).When(x => x.NextCursorId.HasValue);
    }
}

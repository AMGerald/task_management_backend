using FluentValidation;

namespace TaskManagement.Application.Features.Notifications.Commands.MarkNotificationAsRead;

public class MarkNotificationAsReadValidator : AbstractValidator<MarkNotificationAsReadCommand>
{
    public MarkNotificationAsReadValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}

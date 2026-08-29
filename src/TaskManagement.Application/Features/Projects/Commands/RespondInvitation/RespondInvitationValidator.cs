using FluentValidation;

namespace TaskManagement.Application.Features.Projects.Commands.RespondInvitation;

public class RespondInvitationValidator : AbstractValidator<RespondInvitationCommand>
{
    public RespondInvitationValidator()
    {
        RuleFor(x => x.InvitationId).GreaterThan(0);
    }
}

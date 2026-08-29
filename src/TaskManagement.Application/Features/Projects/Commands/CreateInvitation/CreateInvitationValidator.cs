using FluentValidation;

namespace TaskManagement.Application.Features.Projects.Commands.CreateInvitation;

public class CreateInvitationValidator : AbstractValidator<CreateInvitationCommand>
{
    public CreateInvitationValidator()
    {
        RuleFor(x => x.ProjectId).GreaterThan(0);
        RuleFor(x => x.EmailUserInvitated).NotEmpty().EmailAddress();
    }
}

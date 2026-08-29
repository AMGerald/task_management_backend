using FluentValidation;

namespace TaskManagement.Application.Features.Attachments.Commands.CreateAttachment;

public class CreateAttachmentValidator : AbstractValidator<CreateAttachmentCommand>
{
    public CreateAttachmentValidator()
    {
        RuleFor(x => x.TaskId).GreaterThan(0);
        RuleFor(x => x.File).NotNull();
    }
}

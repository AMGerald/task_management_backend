using FluentValidation;

namespace TaskManagement.Application.Features.Attachments.Commands.UpdateAttachment;

public class UpdateAttachmentValidator : AbstractValidator<UpdateAttachmentCommand>
{
    public UpdateAttachmentValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.File).NotNull();
    }
}

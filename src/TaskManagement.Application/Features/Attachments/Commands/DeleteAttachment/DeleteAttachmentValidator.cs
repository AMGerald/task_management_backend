using FluentValidation;

namespace TaskManagement.Application.Features.Attachments.Commands.DeleteAttachment;

public class DeleteAttachmentValidator : AbstractValidator<DeleteAttachmentCommand>
{
    public DeleteAttachmentValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}

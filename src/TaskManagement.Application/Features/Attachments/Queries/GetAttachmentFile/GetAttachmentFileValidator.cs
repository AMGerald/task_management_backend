using FluentValidation;

namespace TaskManagement.Application.Features.Attachments.Queries.GetAttachmentFile;

public class GetAttachmentFileValidator : AbstractValidator<GetAttachmentFileQuery>
{
    public GetAttachmentFileValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}

using FluentValidation;

namespace TaskManagement.Application.Features.Attachments.Queries.GetAttachmentById;

public class GetAttachmentByIdValidator : AbstractValidator<GetAttachmentByIdQuery>
{
    public GetAttachmentByIdValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}

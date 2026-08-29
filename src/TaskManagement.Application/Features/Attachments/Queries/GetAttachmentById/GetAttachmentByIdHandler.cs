using FluentValidation;
using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Application.Abstractions.Security;

namespace TaskManagement.Application.Features.Attachments.Queries.GetAttachmentById;

public class GetAttachmentByIdHandler
{
    private readonly IAttachmentRepository _attachmentRepository;
    private readonly IProjectAccessService _projectAccessService;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<GetAttachmentByIdQuery> _validator;

    public GetAttachmentByIdHandler(
        IAttachmentRepository attachmentRepository,
        IProjectAccessService projectAccessService,
        ICurrentUserService currentUser,
        IValidator<GetAttachmentByIdQuery> validator)
    {
        _attachmentRepository = attachmentRepository;
        _projectAccessService = projectAccessService;
        _currentUser = currentUser;
        _validator = validator;
    }

    public async Task<AttachmentDetailResult> Handle(GetAttachmentByIdQuery query, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(query, cancellationToken);

        var attachment = await _attachmentRepository.GetDetailByIdAsync(query.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Adjunto no encontrado.");

        await _projectAccessService.EnsureMemberAsync(attachment.Task.Project, _currentUser.UserId, cancellationToken);

        return new AttachmentDetailResult(attachment.Id, attachment.TaskId, attachment.Type, attachment.OriginalFileName);
    }
}

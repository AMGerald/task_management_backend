using FluentValidation;
using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Application.Abstractions.Security;
using TaskManagement.Application.Abstractions.Storage;

namespace TaskManagement.Application.Features.Attachments.Queries.GetAttachmentFile;

public class GetAttachmentFileHandler
{
    private readonly IAttachmentRepository _attachmentRepository;
    private readonly IFileStorageService _fileStorageService;
    private readonly IProjectAccessService _projectAccessService;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<GetAttachmentFileQuery> _validator;

    public GetAttachmentFileHandler(
        IAttachmentRepository attachmentRepository,
        IFileStorageService fileStorageService,
        IProjectAccessService projectAccessService,
        ICurrentUserService currentUser,
        IValidator<GetAttachmentFileQuery> validator)
    {
        _attachmentRepository = attachmentRepository;
        _fileStorageService = fileStorageService;
        _projectAccessService = projectAccessService;
        _currentUser = currentUser;
        _validator = validator;
    }

    public async Task<AttachmentFileResult> Handle(GetAttachmentFileQuery query, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(query, cancellationToken);

        var attachment = await _attachmentRepository.GetDetailByIdAsync(query.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Adjunto no encontrado.");

        await _projectAccessService.EnsureMemberAsync(attachment.Task.Project, _currentUser.UserId, cancellationToken);

        var stream = await _fileStorageService.GetAsync(attachment.Path, cancellationToken);

        return new AttachmentFileResult(stream, attachment.Type, attachment.OriginalFileName);
    }
}

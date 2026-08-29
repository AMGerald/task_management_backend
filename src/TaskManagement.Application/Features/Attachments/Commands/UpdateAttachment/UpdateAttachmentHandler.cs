using FluentValidation;
using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Application.Abstractions.Security;
using TaskManagement.Application.Abstractions.Storage;

namespace TaskManagement.Application.Features.Attachments.Commands.UpdateAttachment;

public class UpdateAttachmentHandler
{
    private readonly IAttachmentRepository _attachmentRepository;
    private readonly IFileStorageService _fileStorageService;
    private readonly IFileValidationService _fileValidationService;
    private readonly IProjectAccessService _projectAccessService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<UpdateAttachmentCommand> _validator;

    public UpdateAttachmentHandler(
        IAttachmentRepository attachmentRepository,
        IFileStorageService fileStorageService,
        IFileValidationService fileValidationService,
        IProjectAccessService projectAccessService,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        IValidator<UpdateAttachmentCommand> validator)
    {
        _attachmentRepository = attachmentRepository;
        _fileStorageService = fileStorageService;
        _fileValidationService = fileValidationService;
        _projectAccessService = projectAccessService;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _validator = validator;
    }

    public async Task<AttachmentResult> Handle(UpdateAttachmentCommand command, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(command, cancellationToken);

        var attachment = await _attachmentRepository.GetDetailByIdAsync(command.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Adjunto no encontrado.");

        var currentUserId = _currentUser.UserId;

        await _projectAccessService.EnsureCanManageTasksAsync(attachment.Task.Project, currentUserId, cancellationToken);

        _fileValidationService.Validate(command.File);

        await _fileStorageService.DeleteAsync(attachment.Path, cancellationToken);
        var storedPath = await _fileStorageService.SaveAsync(command.File.Content, command.File.FileName, cancellationToken);

        attachment.Path = storedPath;
        attachment.Type = command.File.ContentType;
        attachment.OriginalFileName = command.File.FileName;
        attachment.UserId = currentUserId;

        _attachmentRepository.Update(attachment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new AttachmentResult(attachment.Id, attachment.Path, attachment.Type, attachment.OriginalFileName, attachment.TaskId, attachment.UserId);
    }
}

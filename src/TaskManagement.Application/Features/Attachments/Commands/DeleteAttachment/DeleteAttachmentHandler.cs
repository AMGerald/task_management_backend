using FluentValidation;
using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Application.Abstractions.Security;
using TaskManagement.Application.Abstractions.Storage;

namespace TaskManagement.Application.Features.Attachments.Commands.DeleteAttachment;

public class DeleteAttachmentHandler
{
    private readonly IAttachmentRepository _attachmentRepository;
    private readonly IFileStorageService _fileStorageService;
    private readonly IProjectAccessService _projectAccessService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<DeleteAttachmentCommand> _validator;

    public DeleteAttachmentHandler(
        IAttachmentRepository attachmentRepository,
        IFileStorageService fileStorageService,
        IProjectAccessService projectAccessService,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        IValidator<DeleteAttachmentCommand> validator)
    {
        _attachmentRepository = attachmentRepository;
        _fileStorageService = fileStorageService;
        _projectAccessService = projectAccessService;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _validator = validator;
    }

    public async Task Handle(DeleteAttachmentCommand command, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(command, cancellationToken);

        var attachment = await _attachmentRepository.GetDetailByIdAsync(command.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Adjunto no encontrado.");

        await _projectAccessService.EnsureCanManageTasksAsync(attachment.Task.Project, _currentUser.UserId, cancellationToken);

        await _fileStorageService.DeleteAsync(attachment.Path, cancellationToken);
        _attachmentRepository.Remove(attachment);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}

using FluentValidation;
using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Application.Abstractions.Security;
using TaskManagement.Application.Abstractions.Storage;
using TaskManagement.Application.Abstractions.Tasks;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Features.Attachments.Commands.CreateAttachment;

public class CreateAttachmentHandler
{
    private readonly ITaskItemRepository _taskItemRepository;
    private readonly IAttachmentRepository _attachmentRepository;
    private readonly IFileStorageService _fileStorageService;
    private readonly IFileValidationService _fileValidationService;
    private readonly IProjectAccessService _projectAccessService;
    private readonly IAttachmentQuotaService _attachmentQuotaService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<CreateAttachmentCommand> _validator;

    public CreateAttachmentHandler(
        ITaskItemRepository taskItemRepository,
        IAttachmentRepository attachmentRepository,
        IFileStorageService fileStorageService,
        IFileValidationService fileValidationService,
        IProjectAccessService projectAccessService,
        IAttachmentQuotaService attachmentQuotaService,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        IValidator<CreateAttachmentCommand> validator)
    {
        _taskItemRepository = taskItemRepository;
        _attachmentRepository = attachmentRepository;
        _fileStorageService = fileStorageService;
        _fileValidationService = fileValidationService;
        _projectAccessService = projectAccessService;
        _attachmentQuotaService = attachmentQuotaService;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _validator = validator;
    }

    public async Task<AttachmentResult> Handle(CreateAttachmentCommand command, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(command, cancellationToken);

        var task = await _taskItemRepository.GetDetailByIdAsync(command.TaskId, cancellationToken)
            ?? throw new KeyNotFoundException("Tarea no encontrada.");

        var currentUserId = _currentUser.UserId;

        await _projectAccessService.EnsureCanManageTasksAsync(task.Project, currentUserId, cancellationToken);

        _fileValidationService.Validate(command.File);

        await _attachmentQuotaService.EnsureWithinLimitAsync(task.Attachments.Count + 1, cancellationToken);

        var storedPath = await _fileStorageService.SaveAsync(command.File.Content, command.File.FileName, cancellationToken);

        var attachment = new Attachment
        {
            Path = storedPath,
            Type = command.File.ContentType,
            OriginalFileName = command.File.FileName,
            TaskId = task.Id,
            UserId = currentUserId
        };

        await _attachmentRepository.AddAsync(attachment, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new AttachmentResult(attachment.Id, attachment.Path, attachment.Type, attachment.OriginalFileName, attachment.TaskId, attachment.UserId);
    }
}

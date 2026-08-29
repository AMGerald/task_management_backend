using FluentValidation;
using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Application.Abstractions.Security;
using TaskManagement.Application.Abstractions.Storage;

namespace TaskManagement.Application.Features.Tasks.Commands.DeleteTask;

public class DeleteTaskHandler
{
    private readonly ITaskItemRepository _taskItemRepository;
    private readonly IAttachmentRepository _attachmentRepository;
    private readonly IFileStorageService _fileStorageService;
    private readonly IProjectAccessService _projectAccessService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<DeleteTaskCommand> _validator;

    public DeleteTaskHandler(
        ITaskItemRepository taskItemRepository,
        IAttachmentRepository attachmentRepository,
        IFileStorageService fileStorageService,
        IProjectAccessService projectAccessService,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        IValidator<DeleteTaskCommand> validator)
    {
        _taskItemRepository = taskItemRepository;
        _attachmentRepository = attachmentRepository;
        _fileStorageService = fileStorageService;
        _projectAccessService = projectAccessService;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _validator = validator;
    }

    public async Task Handle(DeleteTaskCommand command, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(command, cancellationToken);

        var task = await _taskItemRepository.GetDetailByIdAsync(command.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Tarea no encontrada.");

        await _projectAccessService.EnsureCanManageTasksAsync(task.Project, _currentUser.UserId, cancellationToken);

        foreach (var attachment in task.Attachments.ToList())
        {
            await _fileStorageService.DeleteAsync(attachment.Path, cancellationToken);
            _attachmentRepository.Remove(attachment);
        }

        _taskItemRepository.Remove(task);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}

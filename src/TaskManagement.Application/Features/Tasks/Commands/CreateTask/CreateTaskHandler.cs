using FluentValidation;
using TaskManagement.Application.Abstractions.Notifications;
using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Application.Abstractions.Security;
using TaskManagement.Application.Abstractions.Storage;
using TaskManagement.Application.Abstractions.Tasks;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Features.Tasks.Commands.CreateTask;

public class CreateTaskHandler
{
    private readonly IProjectRepository _projectRepository;
    private readonly IUserRepository _userRepository;
    private readonly ITaskItemRepository _taskItemRepository;
    private readonly IAttachmentRepository _attachmentRepository;
    private readonly IFileStorageService _fileStorageService;
    private readonly IProjectAccessService _projectAccessService;
    private readonly IAttachmentQuotaService _attachmentQuotaService;
    private readonly IFileValidationService _fileValidationService;
    private readonly ITaskNotificationService _taskNotificationService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<CreateTaskCommand> _validator;

    public CreateTaskHandler(
        IProjectRepository projectRepository,
        IUserRepository userRepository,
        ITaskItemRepository taskItemRepository,
        IAttachmentRepository attachmentRepository,
        IFileStorageService fileStorageService,
        IProjectAccessService projectAccessService,
        IAttachmentQuotaService attachmentQuotaService,
        IFileValidationService fileValidationService,
        ITaskNotificationService taskNotificationService,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        IValidator<CreateTaskCommand> validator)
    {
        _projectRepository = projectRepository;
        _userRepository = userRepository;
        _taskItemRepository = taskItemRepository;
        _attachmentRepository = attachmentRepository;
        _fileStorageService = fileStorageService;
        _projectAccessService = projectAccessService;
        _attachmentQuotaService = attachmentQuotaService;
        _fileValidationService = fileValidationService;
        _taskNotificationService = taskNotificationService;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _validator = validator;
    }

    public async Task<CreateTaskResult> Handle(CreateTaskCommand command, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(command, cancellationToken);

        var project = await _projectRepository.GetByIdAsync(command.ProjectId, cancellationToken)
            ?? throw new KeyNotFoundException("Proyecto no encontrado.");

        var currentUserId = _currentUser.UserId;

        await _projectAccessService.EnsureCanManageTasksAsync(project, currentUserId, cancellationToken);

        var assignedUser = await _userRepository.GetByIdAsync(command.UserAssignedId, cancellationToken)
            ?? throw new KeyNotFoundException("Usuario asignado no encontrado.");

        var isAssignedMember = await _projectAccessService.IsMemberAsync(project, assignedUser.Id, cancellationToken);
        if (!isAssignedMember)
            throw new InvalidOperationException("El usuario asignado no pertenece a este proyecto.");

        if (command.Attachments.Count > 0)
        {
            await _attachmentQuotaService.EnsureWithinLimitAsync(command.Attachments.Count, cancellationToken);

            foreach (var file in command.Attachments)
                _fileValidationService.Validate(file);
        }

        var createdAt = DateTime.UtcNow;
        var startDate = command.StartDate ?? createdAt;

        var task = new TaskItem
        {
            ProjectId = project.Id,
            Name = command.Name,
            Description = command.Description,
            StartDate = startDate,
            EndDate = command.EndDate,
            CreatedAt = createdAt,
            Status = TaskItemStatus.Pendiente,
            IsLapsed = false,
            UserAssignedId = assignedUser.Id,
            CreatedById = currentUserId
        };

        await _taskItemRepository.AddAsync(task, cancellationToken);
        await _taskNotificationService.NotifyTaskAssignedAsync(task, cancellationToken);

        var attachments = new List<Attachment>();
        foreach (var file in command.Attachments)
        {
            var storedPath = await _fileStorageService.SaveAsync(file.Content, file.FileName, cancellationToken);

            var attachment = new Attachment
            {
                Path = storedPath,
                Type = file.ContentType,
                OriginalFileName = file.FileName,
                Task = task,
                UserId = currentUserId
            };

            await _attachmentRepository.AddAsync(attachment, cancellationToken);
            attachments.Add(attachment);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await _taskNotificationService.FlushPendingAsync(cancellationToken);

        return new CreateTaskResult(
            task.Id,
            task.Name,
            task.Description,
            task.StartDate,
            task.EndDate,
            task.CreatedAt,
            task.Status,
            task.ProjectId,
            task.UserAssignedId,
            task.CreatedById,
            attachments.Select(a => new AttachmentResult(a.Id, a.Path, a.Type, a.OriginalFileName)).ToList());
    }
}

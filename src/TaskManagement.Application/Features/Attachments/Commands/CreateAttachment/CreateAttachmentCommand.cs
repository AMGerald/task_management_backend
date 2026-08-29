using TaskManagement.Application.Common;

namespace TaskManagement.Application.Features.Attachments.Commands.CreateAttachment;

public record CreateAttachmentCommand(int TaskId, FileUploadInput File);

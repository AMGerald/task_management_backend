using TaskManagement.Application.Common;

namespace TaskManagement.Application.Features.Attachments.Commands.UpdateAttachment;

public record UpdateAttachmentCommand(int Id, FileUploadInput File);

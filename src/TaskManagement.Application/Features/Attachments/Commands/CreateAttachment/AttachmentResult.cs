namespace TaskManagement.Application.Features.Attachments.Commands.CreateAttachment;

public record AttachmentResult(int Id, string Path, string Type, string OriginalFileName, int TaskId, int UserId);

namespace TaskManagement.Application.Features.Attachments.Commands.UpdateAttachment;

public record AttachmentResult(int Id, string Path, string Type, string OriginalFileName, int TaskId, int UserId);

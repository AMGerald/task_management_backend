namespace TaskManagement.Application.Features.Attachments.Queries.GetAttachmentById;

public record AttachmentDetailResult(int Id, int TaskId, string Type, string OriginalFileName);

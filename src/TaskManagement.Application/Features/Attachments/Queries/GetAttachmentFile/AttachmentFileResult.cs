namespace TaskManagement.Application.Features.Attachments.Queries.GetAttachmentFile;

public record AttachmentFileResult(Stream Content, string ContentType, string FileName);

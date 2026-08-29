namespace TaskManagement.Api.Controllers.Responses;

public record AttachmentDetailResponse(int Id, int TaskId, string Type, string OriginalFileName, string Url);

namespace TaskManagement.Api.Controllers.Requests;

public class CreateAttachmentRequest
{
    public IFormFile File { get; set; } = null!;
    public int TaskId { get; set; }
}

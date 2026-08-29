namespace TaskManagement.Api.Controllers.Requests;

public class UpdateAttachmentRequest
{
    public IFormFile File { get; set; } = null!;
}

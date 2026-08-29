namespace TaskManagement.Api.Controllers.Requests;

public class CreateTaskRequest
{
    public int ProjectId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime? StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int UserAssignedId { get; set; }
    public List<IFormFile>? Attachments { get; set; }
}

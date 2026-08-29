namespace TaskManagement.Api.Controllers.Requests;

public record UpdateMultiTableRequest(string Name, string Value, int? ParentId);

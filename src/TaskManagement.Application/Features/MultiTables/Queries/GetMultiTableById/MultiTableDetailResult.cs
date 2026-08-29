namespace TaskManagement.Application.Features.MultiTables.Queries.GetMultiTableById;

public record MultiTableDetailResult(int Id, string Name, string Value, int? ParentId);

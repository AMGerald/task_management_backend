namespace TaskManagement.Application.Features.MultiTables.Commands.UpdateMultiTable;

public record UpdateMultiTableResult(int Id, string Name, string Value, int? ParentId);

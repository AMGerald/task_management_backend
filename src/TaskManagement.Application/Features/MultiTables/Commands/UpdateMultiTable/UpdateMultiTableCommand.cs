namespace TaskManagement.Application.Features.MultiTables.Commands.UpdateMultiTable;

public record UpdateMultiTableCommand(int Id, string Name, string Value, int? ParentId);

namespace TaskManagement.Application.Features.MultiTables.Queries.GetMultiTables;

public record GetMultiTablesQuery(int Page = 1, int Limit = 10, string? Search = null);

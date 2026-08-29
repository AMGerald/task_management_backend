using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Api.Controllers.Requests;
using TaskManagement.Application.Common;
using TaskManagement.Application.Features.MultiTables.Commands.UpdateMultiTable;
using TaskManagement.Application.Features.MultiTables.Queries.GetMultiTableById;
using TaskManagement.Application.Features.MultiTables.Queries.GetMultiTables;

namespace TaskManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SettingsController : ControllerBase
{
    private readonly GetMultiTablesHandler _getMultiTablesHandler;
    private readonly GetMultiTableByIdHandler _getMultiTableByIdHandler;
    private readonly UpdateMultiTableHandler _updateMultiTableHandler;

    public SettingsController(
        GetMultiTablesHandler getMultiTablesHandler,
        GetMultiTableByIdHandler getMultiTableByIdHandler,
        UpdateMultiTableHandler updateMultiTableHandler)
    {
        _getMultiTablesHandler = getMultiTablesHandler;
        _getMultiTableByIdHandler = getMultiTableByIdHandler;
        _updateMultiTableHandler = updateMultiTableHandler;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<MultiTableListItem>>> GetAll([FromQuery] GetMultiTablesQuery query, CancellationToken cancellationToken)
    {
        var result = await _getMultiTablesHandler.Handle(query, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MultiTableDetailResult>> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _getMultiTableByIdHandler.Handle(new GetMultiTableByIdQuery(id), cancellationToken);
        return Ok(result);
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult<UpdateMultiTableResult>> Update(int id, UpdateMultiTableRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateMultiTableCommand(id, request.Name, request.Value, request.ParentId);
        var result = await _updateMultiTableHandler.Handle(command, cancellationToken);
        return Ok(result);
    }
}

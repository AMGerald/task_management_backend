using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Api.Controllers.Requests;
using TaskManagement.Application.Common;
using TaskManagement.Application.Features.Tasks.Commands.CreateTask;
using TaskManagement.Application.Features.Tasks.Commands.DeleteTask;
using TaskManagement.Application.Features.Tasks.Commands.UpdateTask;
using TaskManagement.Application.Features.Tasks.Commands.UpdateTaskStatus;
using TaskManagement.Application.Features.Tasks.Queries.GetTaskById;
using TaskManagement.Application.Features.Tasks.Queries.GetTasksByProject;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TaskController : ControllerBase
{
    private readonly CreateTaskHandler _createTaskHandler;
    private readonly GetTasksByProjectHandler _getTasksByProjectHandler;
    private readonly GetTaskByIdHandler _getTaskByIdHandler;
    private readonly UpdateTaskHandler _updateTaskHandler;
    private readonly UpdateTaskStatusHandler _updateTaskStatusHandler;
    private readonly DeleteTaskHandler _deleteTaskHandler;

    public TaskController(
        CreateTaskHandler createTaskHandler,
        GetTasksByProjectHandler getTasksByProjectHandler,
        GetTaskByIdHandler getTaskByIdHandler,
        UpdateTaskHandler updateTaskHandler,
        UpdateTaskStatusHandler updateTaskStatusHandler,
        DeleteTaskHandler deleteTaskHandler)
    {
        _createTaskHandler = createTaskHandler;
        _getTasksByProjectHandler = getTasksByProjectHandler;
        _getTaskByIdHandler = getTaskByIdHandler;
        _updateTaskHandler = updateTaskHandler;
        _updateTaskStatusHandler = updateTaskStatusHandler;
        _deleteTaskHandler = deleteTaskHandler;
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<CreateTaskResult>> Create([FromForm] CreateTaskRequest request, CancellationToken cancellationToken)
    {
        var attachments = (request.Attachments ?? new List<IFormFile>())
            .Select(f => new FileUploadInput(f.OpenReadStream(), f.FileName, f.ContentType, f.Length))
            .ToList();

        var command = new CreateTaskCommand(
            request.ProjectId,
            request.Name,
            request.Description,
            request.StartDate,
            request.EndDate,
            request.UserAssignedId,
            attachments);

        var result = await _createTaskHandler.Handle(command, cancellationToken);
        return Ok(result);
    }

    [HttpGet("by_project/{id}")]
    public async Task<ActionResult<PagedResult<TaskListItem>>> GetByProject(
        int id,
        [FromQuery] int page = 1,
        [FromQuery] int limit = 10,
        [FromQuery] int? userAssignedId = null,
        [FromQuery] TaskItemStatus? status = null,
        [FromQuery] bool isLapsed = false,
        CancellationToken cancellationToken = default)
    {
        var query = new GetTasksByProjectQuery(id, page, limit, userAssignedId, status, isLapsed);
        var result = await _getTasksByProjectHandler.Handle(query, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TaskDetailResult>> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _getTaskByIdHandler.Handle(new GetTaskByIdQuery(id), cancellationToken);
        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<UpdateTaskResult>> Update(int id, UpdateTaskRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateTaskCommand(
            id,
            request.Name,
            request.Description,
            request.StartDate,
            request.EndDate,
            request.UserAssignedId);

        var result = await _updateTaskHandler.Handle(command, cancellationToken);
        return Ok(result);
    }

    [HttpPatch("update_status/{id}")]
    public async Task<ActionResult<UpdateTaskStatusResult>> UpdateStatus(int id, UpdateTaskStatusRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateTaskStatusCommand(id, request.Status);
        var result = await _updateTaskStatusHandler.Handle(command, cancellationToken);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _deleteTaskHandler.Handle(new DeleteTaskCommand(id), cancellationToken);
        return NoContent();
    }
}

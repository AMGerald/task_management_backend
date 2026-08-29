using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Api.Controllers.Requests;
using TaskManagement.Api.Controllers.Responses;
using TaskManagement.Application.Common;
using TaskManagement.Application.Features.Attachments.Commands.CreateAttachment;
using TaskManagement.Application.Features.Attachments.Commands.DeleteAttachment;
using TaskManagement.Application.Features.Attachments.Commands.UpdateAttachment;
using TaskManagement.Application.Features.Attachments.Queries.GetAttachmentById;
using TaskManagement.Application.Features.Attachments.Queries.GetAttachmentFile;
using CreateAttachmentResult = TaskManagement.Application.Features.Attachments.Commands.CreateAttachment.AttachmentResult;
using UpdateAttachmentResult = TaskManagement.Application.Features.Attachments.Commands.UpdateAttachment.AttachmentResult;

namespace TaskManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AttachmentController : ControllerBase
{
    private readonly CreateAttachmentHandler _createAttachmentHandler;
    private readonly UpdateAttachmentHandler _updateAttachmentHandler;
    private readonly DeleteAttachmentHandler _deleteAttachmentHandler;
    private readonly GetAttachmentByIdHandler _getAttachmentByIdHandler;
    private readonly GetAttachmentFileHandler _getAttachmentFileHandler;

    public AttachmentController(
        CreateAttachmentHandler createAttachmentHandler,
        UpdateAttachmentHandler updateAttachmentHandler,
        DeleteAttachmentHandler deleteAttachmentHandler,
        GetAttachmentByIdHandler getAttachmentByIdHandler,
        GetAttachmentFileHandler getAttachmentFileHandler)
    {
        _createAttachmentHandler = createAttachmentHandler;
        _updateAttachmentHandler = updateAttachmentHandler;
        _deleteAttachmentHandler = deleteAttachmentHandler;
        _getAttachmentByIdHandler = getAttachmentByIdHandler;
        _getAttachmentFileHandler = getAttachmentFileHandler;
    }

    [HttpPost("for_task")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<CreateAttachmentResult>> CreateForTask([FromForm] CreateAttachmentRequest request, CancellationToken cancellationToken)
    {
        var file = new FileUploadInput(request.File.OpenReadStream(), request.File.FileName, request.File.ContentType, request.File.Length);
        var command = new CreateAttachmentCommand(request.TaskId, file);

        var result = await _createAttachmentHandler.Handle(command, cancellationToken);
        return Ok(result);
    }

    [HttpPut("{id}")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<UpdateAttachmentResult>> Update(int id, [FromForm] UpdateAttachmentRequest request, CancellationToken cancellationToken)
    {
        var file = new FileUploadInput(request.File.OpenReadStream(), request.File.FileName, request.File.ContentType, request.File.Length);
        var command = new UpdateAttachmentCommand(id, file);

        var result = await _updateAttachmentHandler.Handle(command, cancellationToken);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _deleteAttachmentHandler.Handle(new DeleteAttachmentCommand(id), cancellationToken);
        return NoContent();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AttachmentDetailResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _getAttachmentByIdHandler.Handle(new GetAttachmentByIdQuery(id), cancellationToken);

        var url = Url.Action(nameof(GetFile), new { id = result.Id })!;

        return Ok(new AttachmentDetailResponse(result.Id, result.TaskId, result.Type, result.OriginalFileName, url));
    }

    [HttpGet("{id}/file")]
    public async Task<IActionResult> GetFile(int id, CancellationToken cancellationToken)
    {
        var result = await _getAttachmentFileHandler.Handle(new GetAttachmentFileQuery(id), cancellationToken);
        return File(result.Content, result.ContentType, result.FileName);
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Api.Controllers.Requests;
using TaskManagement.Application.Common;
using TaskManagement.Application.Features.Projects.Commands.CreateInvitation;
using TaskManagement.Application.Features.Projects.Commands.CreateProject;
using TaskManagement.Application.Features.Projects.Commands.DeleteProject;
using TaskManagement.Application.Features.Projects.Commands.RemoveProjectMember;
using TaskManagement.Application.Features.Projects.Commands.RespondInvitation;
using TaskManagement.Application.Features.Projects.Commands.UpdateProject;
using TaskManagement.Application.Features.Projects.Queries.GetInvitationsReceived;
using TaskManagement.Application.Features.Projects.Queries.GetProjectById;
using TaskManagement.Application.Features.Projects.Queries.GetProjectMembers;
using TaskManagement.Application.Features.Projects.Queries.GetProjects;

namespace TaskManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProjectsController : ControllerBase
{
    private readonly CreateProjectHandler _createProjectHandler;
    private readonly UpdateProjectHandler _updateProjectHandler;
    private readonly DeleteProjectHandler _deleteProjectHandler;
    private readonly GetProjectByIdHandler _getProjectByIdHandler;
    private readonly GetProjectsHandler _getProjectsHandler;
    private readonly GetProjectMembersHandler _getProjectMembersHandler;
    private readonly CreateInvitationHandler _createInvitationHandler;
    private readonly GetInvitationsReceivedHandler _getInvitationsReceivedHandler;
    private readonly RespondInvitationHandler _respondInvitationHandler;
    private readonly RemoveProjectMemberHandler _removeProjectMemberHandler;

    public ProjectsController(
        CreateProjectHandler createProjectHandler,
        UpdateProjectHandler updateProjectHandler,
        DeleteProjectHandler deleteProjectHandler,
        GetProjectByIdHandler getProjectByIdHandler,
        GetProjectsHandler getProjectsHandler,
        GetProjectMembersHandler getProjectMembersHandler,
        CreateInvitationHandler createInvitationHandler,
        GetInvitationsReceivedHandler getInvitationsReceivedHandler,
        RespondInvitationHandler respondInvitationHandler,
        RemoveProjectMemberHandler removeProjectMemberHandler)
    {
        _createProjectHandler = createProjectHandler;
        _updateProjectHandler = updateProjectHandler;
        _deleteProjectHandler = deleteProjectHandler;
        _getProjectByIdHandler = getProjectByIdHandler;
        _getProjectsHandler = getProjectsHandler;
        _getProjectMembersHandler = getProjectMembersHandler;
        _createInvitationHandler = createInvitationHandler;
        _getInvitationsReceivedHandler = getInvitationsReceivedHandler;
        _respondInvitationHandler = respondInvitationHandler;
        _removeProjectMemberHandler = removeProjectMemberHandler;
    }

    [HttpPost]
    public async Task<ActionResult<CreateProjectResult>> Create(CreateProjectCommand command, CancellationToken cancellationToken)
    {
        var result = await _createProjectHandler.Handle(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProjectDetailResult>> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _getProjectByIdHandler.Handle(new GetProjectByIdQuery(id), cancellationToken);
        return Ok(result);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<ProjectListItem>>> GetAll([FromQuery] GetProjectsQuery query, CancellationToken cancellationToken)
    {
        var result = await _getProjectsHandler.Handle(query, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id}/members")]
    public async Task<ActionResult<List<ProjectMemberItem>>> GetMembers(int id, CancellationToken cancellationToken)
    {
        var result = await _getProjectMembersHandler.Handle(new GetProjectMembersQuery(id), cancellationToken);
        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<UpdateProjectResult>> Update(int id, UpdateProjectRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateProjectCommand(id, request.Title, request.Description, request.Type);
        var result = await _updateProjectHandler.Handle(command, cancellationToken);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _deleteProjectHandler.Handle(new DeleteProjectCommand(id), cancellationToken);
        return NoContent();
    }

    [HttpPost("invitations")]
    public async Task<ActionResult<CreateInvitationResult>> CreateInvitation(CreateInvitationCommand command, CancellationToken cancellationToken)
    {
        var result = await _createInvitationHandler.Handle(command, cancellationToken);
        return Ok(result);
    }

    [HttpGet("invitations_received")]
    public async Task<ActionResult<PagedResult<InvitationReceivedItem>>> GetInvitationsReceived(
        [FromQuery] GetInvitationsReceivedQuery query, CancellationToken cancellationToken)
    {
        var result = await _getInvitationsReceivedHandler.Handle(query, cancellationToken);
        return Ok(result);
    }

    [HttpPost("response_invitation")]
    public async Task<ActionResult<RespondInvitationResult>> RespondInvitation(RespondInvitationCommand command, CancellationToken cancellationToken)
    {
        var result = await _respondInvitationHandler.Handle(command, cancellationToken);
        return Ok(result);
    }

    [HttpDelete("delete_users_invitated")]
    public async Task<IActionResult> RemoveProjectMember(RemoveProjectMemberCommand command, CancellationToken cancellationToken)
    {
        await _removeProjectMemberHandler.Handle(command, cancellationToken);
        return NoContent();
    }
}

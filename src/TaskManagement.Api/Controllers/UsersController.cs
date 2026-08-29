using Microsoft.AspNetCore.Mvc;
using TaskManagement.Application.Common;
using TaskManagement.Application.Features.Users.Commands.CreateUser;
using TaskManagement.Application.Features.Users.Queries.GetUsers;

namespace TaskManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly CreateUserHandler _createUserHandler;
    private readonly GetUsersHandler _getUsersHandler;

    public UsersController(CreateUserHandler createUserHandler, GetUsersHandler getUsersHandler)
    {
        _createUserHandler = createUserHandler;
        _getUsersHandler = getUsersHandler;
    }

    [HttpPost]
    public async Task<ActionResult<CreateUserResult>> Create(CreateUserCommand command, CancellationToken cancellationToken)
    {
        var result = await _createUserHandler.Handle(command, cancellationToken);
        return CreatedAtAction(nameof(Create), new { id = result.Id }, result);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<UserListItem>>> GetAll([FromQuery] GetUsersQuery query, CancellationToken cancellationToken)
    {
        var result = await _getUsersHandler.Handle(query, cancellationToken);
        return Ok(result);
    }
}

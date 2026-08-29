using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManagement.Application.Features.Users.Commands.CreateUser;

public record CreateUserCommand(
    string Username,
    string Name,
    string LastName,
    string Email,
    string Password);

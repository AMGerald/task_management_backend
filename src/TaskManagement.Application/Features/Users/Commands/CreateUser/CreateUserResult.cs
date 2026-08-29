using System;
using System.Collections.Generic;
using System.Text;
namespace TaskManagement.Application.Features.Users.Commands.CreateUser;

public record CreateUserResult(int Id, string Username, string Email);

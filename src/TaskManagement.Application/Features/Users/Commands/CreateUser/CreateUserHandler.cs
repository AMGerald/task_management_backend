using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using TaskManagement.Application.Abstractions.Email;
using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Application.Abstractions.Security;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Features.Users.Commands.CreateUser;

public class CreateUserHandler
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IEmailSender _emailSender;
    private readonly IValidator<CreateUserCommand> _validator;

    public CreateUserHandler(
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        IEmailSender emailSender,
        IValidator<CreateUserCommand> validator)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _emailSender = emailSender;
        _validator = validator;
    }

    public async Task<CreateUserResult> Handle(CreateUserCommand command, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(command, cancellationToken);

        var existingUser = await _userRepository.GetByEmailAsync(command.Email, cancellationToken);
        if (existingUser is not null)
            throw new InvalidOperationException($"Ya existe un usuario con el email '{command.Email}'.");

        var user = new User
        {
            Username = command.Username,
            Name = command.Name,
            LastName = command.LastName,
            Email = command.Email,
            Password = _passwordHasher.Hash(command.Password)
        };

        await _userRepository.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _emailSender.EnqueueAsync(new EmailMessage(
            user.Email,
            "¡Bienvenido a Task Management!",
            $"<p>Hola {user.Name},</p><p>Tu cuenta se creó correctamente. ¡Bienvenido a Task Management!</p>"),
            cancellationToken);

        return new CreateUserResult(user.Id, user.Username, user.Email);
    }
}

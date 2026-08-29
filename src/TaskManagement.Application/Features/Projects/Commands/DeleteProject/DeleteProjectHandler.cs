using FluentValidation;
using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Application.Abstractions.Security;
using TaskManagement.Application.Common.Exceptions;

namespace TaskManagement.Application.Features.Projects.Commands.DeleteProject;

public class DeleteProjectHandler
{
    private readonly IProjectRepository _projectRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<DeleteProjectCommand> _validator;

    public DeleteProjectHandler(
        IProjectRepository projectRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        IValidator<DeleteProjectCommand> validator)
    {
        _projectRepository = projectRepository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _validator = validator;
    }

    public async Task Handle(DeleteProjectCommand command, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(command, cancellationToken);

        var project = await _projectRepository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Proyecto no encontrado.");

        if (project.CreatedById != _currentUser.UserId)
            throw new ForbiddenAccessException("No tienes permisos para eliminar este proyecto.");

        _projectRepository.Remove(project);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}

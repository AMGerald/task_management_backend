using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using TaskManagement.Application.Features.Auth.Commands.Login;
using TaskManagement.Application.Features.Auth.Commands.Logout;
using TaskManagement.Application.Features.Auth.Commands.RefreshToken;
using TaskManagement.Application.Features.MultiTables.Commands.UpdateMultiTable;
using TaskManagement.Application.Features.MultiTables.Queries.GetMultiTableById;
using TaskManagement.Application.Features.MultiTables.Queries.GetMultiTables;
using TaskManagement.Application.Features.Notifications.Commands.MarkNotificationAsRead;
using TaskManagement.Application.Features.Notifications.Queries.GetNotifications;
using TaskManagement.Application.Features.Projects.Commands.CreateInvitation;
using TaskManagement.Application.Features.Projects.Commands.CreateProject;
using TaskManagement.Application.Features.Projects.Commands.DeleteProject;
using TaskManagement.Application.Features.Projects.Commands.UpdateProject;
using TaskManagement.Application.Features.Projects.Queries.GetInvitationsReceived;
using TaskManagement.Application.Features.Projects.Commands.RemoveProjectMember;
using TaskManagement.Application.Features.Projects.Commands.RespondInvitation;
using TaskManagement.Application.Features.Projects.Queries.GetProjectById;
using TaskManagement.Application.Features.Projects.Queries.GetProjectMembers;
using TaskManagement.Application.Features.Projects.Queries.GetProjects;
using TaskManagement.Application.Abstractions.Notifications;
using TaskManagement.Application.Abstractions.Security;
using TaskManagement.Application.Abstractions.Storage;
using TaskManagement.Application.Abstractions.Tasks;
using TaskManagement.Application.Features.Attachments.Commands.CreateAttachment;
using TaskManagement.Application.Features.Attachments.Commands.DeleteAttachment;
using TaskManagement.Application.Features.Attachments.Commands.UpdateAttachment;
using TaskManagement.Application.Features.Attachments.Queries.GetAttachmentById;
using TaskManagement.Application.Features.Attachments.Queries.GetAttachmentFile;
using TaskManagement.Application.Features.Tasks.Commands.CreateTask;
using TaskManagement.Application.Features.Tasks.Commands.DeleteTask;
using TaskManagement.Application.Features.Tasks.Commands.UpdateTask;
using TaskManagement.Application.Features.Tasks.Commands.UpdateTaskStatus;
using TaskManagement.Application.Features.Tasks.Queries.GetTaskById;
using TaskManagement.Application.Features.Tasks.Queries.GetTasksByProject;
using TaskManagement.Application.Features.Users.Commands.CreateUser;
using TaskManagement.Application.Features.Users.Queries.GetUsers;
using TaskManagement.Application.Services;

namespace TaskManagement.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        services.AddScoped<CreateUserHandler>();
        services.AddScoped<GetUsersHandler>();
        services.AddScoped<LoginHandler>();
        services.AddScoped<RefreshTokenHandler>();
        services.AddScoped<LogoutHandler>();

        services.AddScoped<CreateProjectHandler>();
        services.AddScoped<UpdateProjectHandler>();
        services.AddScoped<DeleteProjectHandler>();
        services.AddScoped<GetProjectByIdHandler>();
        services.AddScoped<GetProjectsHandler>();
        services.AddScoped<GetProjectMembersHandler>();

        services.AddScoped<CreateInvitationHandler>();
        services.AddScoped<GetInvitationsReceivedHandler>();
        services.AddScoped<RespondInvitationHandler>();
        services.AddScoped<RemoveProjectMemberHandler>();

        services.AddScoped<GetMultiTablesHandler>();
        services.AddScoped<GetMultiTableByIdHandler>();
        services.AddScoped<UpdateMultiTableHandler>();

        services.AddScoped<IProjectAccessService, ProjectAccessService>();
        services.AddScoped<IAttachmentQuotaService, AttachmentQuotaService>();
        services.AddScoped<IFileValidationService, FileValidationService>();
        services.AddScoped<ITaskNotificationService, TaskNotificationService>();
        services.AddScoped<IInvitationNotificationService, InvitationNotificationService>();

        services.AddScoped<CreateTaskHandler>();
        services.AddScoped<GetTasksByProjectHandler>();
        services.AddScoped<GetTaskByIdHandler>();
        services.AddScoped<UpdateTaskHandler>();
        services.AddScoped<UpdateTaskStatusHandler>();
        services.AddScoped<DeleteTaskHandler>();

        services.AddScoped<CreateAttachmentHandler>();
        services.AddScoped<UpdateAttachmentHandler>();
        services.AddScoped<DeleteAttachmentHandler>();
        services.AddScoped<GetAttachmentByIdHandler>();
        services.AddScoped<GetAttachmentFileHandler>();

        services.AddScoped<GetNotificationsHandler>();
        services.AddScoped<MarkNotificationAsReadHandler>();

        return services;
    }
}

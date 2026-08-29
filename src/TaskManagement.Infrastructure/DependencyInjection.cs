using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using TaskManagement.Application.Abstractions.Email;
using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Application.Abstractions.Security;
using TaskManagement.Application.Abstractions.Storage;
using TaskManagement.Application.Common;
using TaskManagement.Infrastructure.BackgroundServices;
using TaskManagement.Infrastructure.Email;
using TaskManagement.Infrastructure.Persistence;
using TaskManagement.Infrastructure.Persistence.Repositories;
using TaskManagement.Infrastructure.Security;
using TaskManagement.Infrastructure.Storage;

namespace TaskManagement.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AppDbContext>());

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<ILabelRepository, LabelRepository>();
        services.AddScoped<IProjectLabelRepository, ProjectLabelRepository>();
        services.AddScoped<IUserProjectRepository, UserProjectRepository>();
        services.AddScoped<IUserInvitationRepository, UserInvitationRepository>();
        services.AddScoped<ITaskItemRepository, TaskItemRepository>();
        services.AddScoped<IAttachmentRepository, AttachmentRepository>();
        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddScoped<IMultiTableRepository, MultiTableRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();

        services.Configure<JwtSettings>(configuration.GetSection("Jwt"));
        services.AddSingleton(sp => sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<JwtSettings>>().Value);
        services.AddScoped<ITokenService, JwtTokenService>();

        services.Configure<FileStorageSettings>(configuration.GetSection("FileStorage"));
        services.AddScoped<IFileStorageService, LocalDiskFileStorageService>();

        services.AddHostedService<TaskDueDateSweepService>();

        services.Configure<SmtpSettings>(configuration.GetSection("Smtp"));
        services.AddSingleton<EmailQueue>();
        services.AddSingleton<IEmailSender>(sp => sp.GetRequiredService<EmailQueue>());
        services.AddHostedService<EmailDispatcherBackgroundService>();

        return services;
    }
}
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TaskManagement.Application.Abstractions.Notifications;
using TaskManagement.Application.Abstractions.Persistence;

namespace TaskManagement.Infrastructure.BackgroundServices;

public class TaskDueDateSweepService : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(15);
    private static readonly TimeSpan DueSoonWindow = TimeSpan.FromHours(24);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<TaskDueDateSweepService> _logger;

    public TaskDueDateSweepService(IServiceScopeFactory scopeFactory, ILogger<TaskDueDateSweepService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Interval);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await RunSweepAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al ejecutar el sweep de vencimiento de tareas.");
            }

            try
            {
                await timer.WaitForNextTickAsync(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    private async Task RunSweepAsync(CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();

        var taskItemRepository = scope.ServiceProvider.GetRequiredService<ITaskItemRepository>();
        var taskNotificationService = scope.ServiceProvider.GetRequiredService<ITaskNotificationService>();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        var now = DateTime.UtcNow;

        var lapsedCandidates = await taskItemRepository.GetLapseCandidatesAsync(now, cancellationToken);
        foreach (var task in lapsedCandidates)
            task.IsLapsed = true;

        var dueSoonCandidates = await taskItemRepository.GetDueSoonCandidatesAsync(now, now.Add(DueSoonWindow), cancellationToken);
        foreach (var task in dueSoonCandidates)
        {
            await taskNotificationService.NotifyTaskDueSoonAsync(task, cancellationToken);
            task.DueSoonNotifiedAt = now;
        }

        if (lapsedCandidates.Count > 0 || dueSoonCandidates.Count > 0)
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
            await taskNotificationService.FlushPendingAsync(cancellationToken);
        }
    }
}

using AppointmentManagementSystem.Backend.AppointmentApp.API.Data;
using AppointmentManagementSystem.Backend.AppointmentApp.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AppointmentManagementSystem.Backend.AppointmentApp.API.Services;

public class TaskArchiveBackgroundService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IAppointmentCacheService _cacheService;
    private readonly ILogger<TaskArchiveBackgroundService> _logger;

    public TaskArchiveBackgroundService(
        IServiceProvider serviceProvider,
        IAppointmentCacheService cacheService,
        ILogger<TaskArchiveBackgroundService> logger)
    {
        _serviceProvider = serviceProvider;
        _cacheService = cacheService;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Task archive background service started.");

        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(2));

        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                await ArchiveCompletedTasksAsync(stoppingToken);
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Task archive background service is stopping.");
        }
    }

    private async Task ArchiveCompletedTasksAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var cutoff = DateTime.UtcNow.AddSeconds(-5);
        var tasksToArchive = await dbContext.Appointments
            .Where(t => t.AppointmentStatus == AppointmentModel.Status.Completed && t.UpdatedAt <= cutoff)
            .ToListAsync(cancellationToken);

        if (tasksToArchive.Count == 0)
        {
            return;
        }

        var now = DateTime.UtcNow;
        foreach (var task in tasksToArchive)
        {
            task.AppointmentStatus = AppointmentModel.Status.Archived;
            task.UpdatedAt = now;
            _cacheService.Remove(task.Id);
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Archived {Count} completed appointment(s).", tasksToArchive.Count);
    }
}

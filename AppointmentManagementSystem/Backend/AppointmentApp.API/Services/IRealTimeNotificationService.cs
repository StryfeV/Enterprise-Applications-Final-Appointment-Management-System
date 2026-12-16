using AppointmentManagementSystem.Backend.AppointmentApp.API.Models;

namespace AppointmentManagementSystem.Backend.AppointmentApp.API.Services;

public interface IRealTimeNotificationService
{
    Task BroadcastTaskCreatedAsync(AppointmentModel task, CancellationToken cancellationToken = default);
    Task BroadcastTaskUpdatedAsync(AppointmentModel task, CancellationToken cancellationToken = default);
    Task BroadcastTaskDeletedAsync(int taskId, CancellationToken cancellationToken = default);
    Task NotifyUserAsync(NotificationModel notification, CancellationToken cancellationToken = default);
}

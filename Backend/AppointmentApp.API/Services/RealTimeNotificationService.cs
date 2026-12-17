using AppointmentManagementSystem.Backend.AppointmentApp.API.Hubs;
using AppointmentManagementSystem.Backend.AppointmentApp.API.Models;
using Microsoft.AspNetCore.SignalR;

namespace AppointmentManagementSystem.Backend.AppointmentApp.API.Services;

public sealed class RealTimeNotificationService(IHubContext<NotificationHub> hubContext)
    : IRealTimeNotificationService
{
    public Task BroadcastTaskCreatedAsync(
        AppointmentModel task,
        CancellationToken cancellationToken = default)
    {
        return hubContext.Clients.All.SendAsync("TaskCreated", task, cancellationToken);
    }

    public Task BroadcastTaskUpdatedAsync(
        AppointmentModel task,
        CancellationToken cancellationToken = default)
    {
        return hubContext.Clients.All.SendAsync("TaskUpdated", task, cancellationToken);
    }

    public Task BroadcastTaskDeletedAsync(
        int taskId,
        CancellationToken cancellationToken = default)
    {
        return hubContext.Clients.All.SendAsync("TaskDeleted", taskId, cancellationToken);
    }

    public Task NotifyUserAsync(
        NotificationModel notification,
        CancellationToken cancellationToken = default)
    {
        return hubContext.Clients
            .Group(NotificationHub.UserGroup(notification.RecipientId.ToString()))
            .SendAsync("NotificationReceived", notification, cancellationToken);
    }
}

using AppointmentManagementSystem.Backend.AppointmentApp.API.Models;
using AppointmentManagementSystem.Backend.AppointmentApp.API.Repositories;
using AppointmentManagementSystem.Backend.AppointmentApp.API.Services;
using Microsoft.AspNetCore.Mvc;

// Notification controller
namespace AppointmentManagementSystem.Backend.AppointmentApp.API.Controllers;

[ApiController]
[Route("api/notifications")]
public class NotificationController(
    IUnitOfWork unitOfWork,
    IRealTimeNotificationService realTimeNotificationService) : ControllerBase
{
    // Get notifications and contents from query
    [HttpGet]
    public async Task<ActionResult<IEnumerable<NotificationModel>>> GetNotifications(
        [FromQuery] int? recipientId,
        [FromQuery] bool? unreadOnly,
        CancellationToken cancellationToken)
    {
        var notifications = await unitOfWork.Notifications.GetAllAsync(cancellationToken);
        var filtered = notifications.AsEnumerable();

        // If recepientId = not null (essentially) it filters where the notification goes
        if (recipientId.HasValue)
        {
            filtered = filtered.Where(notification => notification.RecipientId == recipientId.Value);
        }

        if (unreadOnly == true)
        {
            filtered = filtered.Where(notification => !notification.IsRead);
        }

        return Ok(filtered.OrderByDescending(notification => notification.CreatedAt));
    }

    // Get notification by id
    [HttpGet("{id:int}")]
    public async Task<ActionResult<NotificationModel>> GetNotification(
        int id,
        CancellationToken cancellationToken)
    {
        var notification = await unitOfWork.Notifications.GetByIdAsync(id, cancellationToken);
        return notification is null ? NotFound() : Ok(notification);
    }

    // Creates notification
    [HttpPost]
    public async Task<ActionResult<NotificationModel>> CreateNotification(
        NotificationModel notification,
        CancellationToken cancellationToken)
    {
        if (!await unitOfWork.Users.ExistsAsync(notification.RecipientId, cancellationToken))
        {
            return BadRequest("RecipientId must reference an existing user.");
        }

        notification.CreatedAt = DateTime.UtcNow;
        await unitOfWork.Notifications.AddAsync(notification, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await realTimeNotificationService.NotifyUserAsync(notification, cancellationToken);

        return CreatedAtAction(nameof(GetNotification), new { id = notification.Id }, notification);
    }

    // Updates notification by id
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateNotification(
        int id,
        NotificationModel notification,
        CancellationToken cancellationToken)
    {
        if (id != notification.Id)
        {
            return BadRequest("The route id must match the notification id.");
        }

        var existingNotification = await unitOfWork.Notifications.GetByIdAsync(id, cancellationToken);
        if (existingNotification is null)
        {
            return NotFound();
        }

        if (!await unitOfWork.Users.ExistsAsync(notification.RecipientId, cancellationToken))
        {
            return BadRequest("RecipientId must reference an existing user.");
        }

        existingNotification.RecipientId = notification.RecipientId;
        existingNotification.Message = notification.Message;
        existingNotification.IsRead = notification.IsRead;
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    // Deletes notification by id
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteNotification(int id, CancellationToken cancellationToken)
    {
        var notification = await unitOfWork.Notifications.GetByIdAsync(id, cancellationToken);
        if (notification is null)
        {
            return NotFound();
        }

        unitOfWork.Notifications.Delete(notification);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}
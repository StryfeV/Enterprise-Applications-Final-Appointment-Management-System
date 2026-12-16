using AppointmentManagementSystem.Backend.AppointmentApp.API.Data;
using AppointmentManagementSystem.Backend.AppointmentApp.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AppointmentManagementSystem.Backend.AppointmentApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationController(AppDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<NotificationModel>>> GetNotifications(
        [FromQuery] int? recipientId,
        [FromQuery] bool? unreadOnly)
    {
        var query = dbContext.Notifications.AsNoTracking().AsQueryable();

        if (recipientId.HasValue)
        {
            query = query.Where(notification => notification.RecipientId == recipientId.Value);
        }

        if (unreadOnly == true)
        {
            query = query.Where(notification => !notification.IsRead);
        }

        return Ok(await query
            .OrderByDescending(notification => notification.CreatedAt)
            .ToListAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<NotificationModel>> GetNotification(int id)
    {
        var notification = await dbContext.Notifications
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id);

        return notification is null ? NotFound() : Ok(notification);
    }

    [HttpPost]
    public async Task<ActionResult<NotificationModel>> CreateNotification(NotificationModel notification)
    {
        notification.CreatedAt = DateTime.UtcNow;
        dbContext.Notifications.Add(notification);
        await dbContext.SaveChangesAsync();

        return CreatedAtAction(nameof(GetNotification), new { id = notification.Id }, notification);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateNotification(int id, NotificationModel notification)
    {
        if (id != notification.Id)
        {
            return BadRequest("The route id must match the notification id.");
        }

        var existingNotification = await dbContext.Notifications.FindAsync(id);
        if (existingNotification is null)
        {
            return NotFound();
        }

        existingNotification.RecipientId = notification.RecipientId;
        existingNotification.Message = notification.Message;
        existingNotification.IsRead = notification.IsRead;

        await dbContext.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteNotification(int id)
    {
        var notification = await dbContext.Notifications.FindAsync(id);
        if (notification is null)
        {
            return NotFound();
        }

        dbContext.Notifications.Remove(notification);
        await dbContext.SaveChangesAsync();
        return NoContent();
    }
}

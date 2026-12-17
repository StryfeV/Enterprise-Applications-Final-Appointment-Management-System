using AppointmentManagementSystem.Backend.AppointmentApp.API.Contracts;
using AppointmentManagementSystem.Backend.AppointmentApp.API.Models;
using AppointmentManagementSystem.Backend.AppointmentApp.API.Repositories;
using AppointmentManagementSystem.Backend.AppointmentApp.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppointmentManagementSystem.Backend.AppointmentApp.API.Controllers;

// Task controller
[ApiController]
[Authorize]
[Route("api/tasks")]
public class TaskController(
    IUnitOfWork unitOfWork,
    IRealTimeNotificationService realTimeNotificationService,
    IAppointmentCacheService cacheService) : ControllerBase
{
    // Get task (Returns paged result)
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<AppointmentModel>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<AppointmentModel>>> GetTasks(
        [FromQuery] TaskQueryParameters parameters,
        CancellationToken cancellationToken)
    {
        return Ok(await unitOfWork.Tasks.GetPagedAsync(parameters, cancellationToken));
    }

    // Get task by id
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(AppointmentModel), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AppointmentModel>> GetTask(
        int id,
        CancellationToken cancellationToken)
    {
        if (cacheService.TryGet<AppointmentModel>(id, out var cachedTask) && cachedTask is not null)
        {
            Response.Headers["X-Cache"] = "HIT";
            return Ok(cachedTask);
        }

        await Task.Delay(2000, cancellationToken);

        var task = await unitOfWork.Tasks.GetByIdAsync(id, cancellationToken);
        if (task is null)
        {
            return NotFound();
        }

        cacheService.Set(id, task);
        Response.Headers["X-Cache"] = "MISS";
        return Ok(task);
    }

    // Update task by id
    [HttpPost]
    [ProducesResponseType(typeof(AppointmentModel), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AppointmentModel>> CreateTask(
        AppointmentModel task,
        CancellationToken cancellationToken)
    {
        if (!await UserReferencesExistAsync(task, cancellationToken))
        {
            return BadRequest("CreatedById and AssignedToId must reference existing users.");
        }

        if (task.EndDateTime <= task.StartDateTime)
        {
            ModelState.AddModelError(nameof(task.EndDateTime), "EndDateTime must be after StartDateTime.");
            return ValidationProblem(ModelState);
        }

        task.CreatedAt = DateTime.UtcNow;
        task.UpdatedAt = task.CreatedAt;
        await unitOfWork.Tasks.AddAsync(task, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await realTimeNotificationService.BroadcastTaskCreatedAsync(task, cancellationToken);

        return CreatedAtAction(nameof(GetTask), new { id = task.Id }, task);
    }

    // Update task by id
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateTask(
        int id,
        AppointmentModel task,
        CancellationToken cancellationToken)
    {
        if (id != task.Id)
        {
            return BadRequest("The route id must match the task id.");
        }

        if (!await UserReferencesExistAsync(task, cancellationToken))
        {
            return BadRequest("CreatedById and AssignedToId must reference existing users.");
        }

        if (task.EndDateTime <= task.StartDateTime)
        {
            ModelState.AddModelError(nameof(task.EndDateTime), "EndDateTime must be after StartDateTime.");
            return ValidationProblem(ModelState);
        }

        var existingTask = await unitOfWork.Tasks.GetByIdAsync(id, cancellationToken);
        if (existingTask is null)
        {
            return NotFound();
        }

        existingTask.Title = task.Title;
        existingTask.Description = task.Description;
        existingTask.CreatedById = task.CreatedById;
        existingTask.AssignedToId = task.AssignedToId;
        existingTask.AppointmentStatus = task.AppointmentStatus;
        existingTask.StartDateTime = task.StartDateTime;
        existingTask.EndDateTime = task.EndDateTime;
        existingTask.UpdatedAt = DateTime.UtcNow;

        await unitOfWork.SaveChangesAsync(cancellationToken);
        cacheService.Remove(id);
        await realTimeNotificationService.BroadcastTaskUpdatedAsync(existingTask, cancellationToken);
        return NoContent();
    }

    // Delete task by id
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteTask(int id, CancellationToken cancellationToken)
    {
        var task = await unitOfWork.Tasks.GetByIdAsync(id, cancellationToken);
        if (task is null)
        {
            return NotFound();
        }

        unitOfWork.Tasks.Delete(task);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        cacheService.Remove(id);
        await realTimeNotificationService.BroadcastTaskDeletedAsync(id, cancellationToken);
        return NoContent();
    }

    private async Task<bool> UserReferencesExistAsync(
        AppointmentModel task,
        CancellationToken cancellationToken)
    {
        return await unitOfWork.Users.ExistsAsync(task.CreatedById, cancellationToken) &&
               await unitOfWork.Users.ExistsAsync(task.AssignedToId, cancellationToken);
    }
}

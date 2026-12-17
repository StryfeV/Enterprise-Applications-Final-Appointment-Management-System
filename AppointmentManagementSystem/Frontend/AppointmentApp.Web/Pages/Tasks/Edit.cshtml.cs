using AppointmentManagementSystem.Backend.AppointmentApp.API.Models;
using AppointmentManagementSystem.Backend.AppointmentApp.API.Repositories;
using AppointmentManagementSystem.Backend.AppointmentApp.API.Services;
using AppointmentManagementSystem.Frontend.AppointmentApp.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AppointmentManagementSystem.Frontend.AppointmentApp.Web.Pages.Tasks;

// Edit page model/details
// Essentially the edit controller for the page
public class EditModel(
    IUnitOfWork unitOfWork,
    IRealTimeNotificationService realTimeNotificationService) : PageModel
{
    [BindProperty]
    public TaskFormInput Input { get; set; } = new();

    public IReadOnlyList<UserModel> Users { get; private set; } = [];
    public bool IsEditing => Input.Id > 0;

    public async Task<IActionResult> OnGetAsync(int? id, CancellationToken cancellationToken)
    {
        await LoadUsersAsync(cancellationToken);
        if (id is null)
        {
            Input.CreatedById = Users.FirstOrDefault()?.Id ?? 0;
            Input.AssignedToId = Users.FirstOrDefault()?.Id ?? 0;
            return Page();
        }

        var task = await unitOfWork.Tasks.GetByIdAsync(id.Value, cancellationToken);
        if (task is null)
        {
            return NotFound();
        }

        // Task input model
        Input = new TaskFormInput
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Status = task.AppointmentStatus,
            AssignedToId = task.AssignedToId,
            CreatedById = task.CreatedById,
            StartDateTime = task.StartDateTime,
            EndDateTime = task.EndDateTime
        };
        return Page();
    }

    // Post 
    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        await LoadUsersAsync(cancellationToken);
        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (Input.EndDateTime <= Input.StartDateTime)
        {
            ModelState.AddModelError(nameof(Input.EndDateTime), "The end time must be after the start time.");
            return Page();
        }

        if (!await unitOfWork.Users.ExistsAsync(Input.CreatedById, cancellationToken) ||
            !await unitOfWork.Users.ExistsAsync(Input.AssignedToId, cancellationToken))
        {
            ModelState.AddModelError(string.Empty, "Choose existing users for the reporter and assignee.");
            return Page();
        }

        if (Input.Id == 0)
        {
            // Appointment model (self explanatory)
            var task = new AppointmentModel
            {
                Title = Input.Title,
                Description = Input.Description ?? string.Empty,
                AppointmentStatus = Input.Status,
                CreatedById = Input.CreatedById,
                AssignedToId = Input.AssignedToId,
                StartDateTime = Input.StartDateTime,
                EndDateTime = Input.EndDateTime,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            await unitOfWork.Tasks.AddAsync(task, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            await realTimeNotificationService.BroadcastTaskCreatedAsync(task, cancellationToken);
            TempData["Toast"] = "Task created successfully.";
            return RedirectToPage("/Tasks/Details", new { id = task.Id });
        }

        // Getting tasks by id
        var existingTask = await unitOfWork.Tasks.GetByIdAsync(Input.Id, cancellationToken);
        if (existingTask is null)
        {
            return NotFound();
        }

        existingTask.Title = Input.Title;
        existingTask.Description = Input.Description ?? string.Empty;
        existingTask.AppointmentStatus = Input.Status;
        existingTask.CreatedById = Input.CreatedById;
        existingTask.AssignedToId = Input.AssignedToId;
        existingTask.StartDateTime = Input.StartDateTime;
        existingTask.EndDateTime = Input.EndDateTime;
        existingTask.UpdatedAt = DateTime.UtcNow;
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await realTimeNotificationService.BroadcastTaskUpdatedAsync(existingTask, cancellationToken);
        TempData["Toast"] = "Task updated successfully.";
        return RedirectToPage("/Tasks/Details", new { id = existingTask.Id });
    }

    private async Task LoadUsersAsync(CancellationToken cancellationToken)
    {
        Users = await unitOfWork.Users.GetAllAsync(cancellationToken);
    }
}

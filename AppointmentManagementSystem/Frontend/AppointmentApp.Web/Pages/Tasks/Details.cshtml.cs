using AppointmentManagementSystem.Backend.AppointmentApp.API.Models;
using AppointmentManagementSystem.Backend.AppointmentApp.API.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AppointmentManagementSystem.Frontend.AppointmentApp.Web.Pages.Tasks;

// Detail page model
public class DetailsModel(IUnitOfWork unitOfWork) : PageModel
{
    public AppointmentModel? TaskItem { get; private set; }
    public UserModel? Assignee { get; private set; }
    public UserModel? Reporter { get; private set; }
    public bool LoadedFromCache { get; private set; }
    public bool CanEdit => TaskItem?.AppointmentStatus != AppointmentModel.Status.Archived;

    // Get task by id (A lot of this content is reused from last group assignment with a little added)
    public async Task<IActionResult> OnGetAsync(int id, bool cached, CancellationToken cancellationToken)
    {
        TaskItem = await unitOfWork.Tasks.GetByIdAsync(id, cancellationToken);
        if (TaskItem is null)
        {
            return NotFound();
        }

        Assignee = await unitOfWork.Users.GetByIdAsync(TaskItem.AssignedToId, cancellationToken);
        Reporter = await unitOfWork.Users.GetByIdAsync(TaskItem.CreatedById, cancellationToken);
        LoadedFromCache = cached;
        return Page();
    }
}

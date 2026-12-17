using AppointmentManagementSystem.Backend.AppointmentApp.API.Contracts;
using AppointmentManagementSystem.Backend.AppointmentApp.API.Models;
using AppointmentManagementSystem.Backend.AppointmentApp.API.Repositories;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AppointmentManagementSystem.Frontend.AppointmentApp.Web.Pages;

// Index page model containing mostly only read only content as you cannot edit in this page.
public class IndexModel(IUnitOfWork unitOfWork) : PageModel
{
    public IReadOnlyList<AppointmentModel> Tasks { get; private set; } = [];
    public IReadOnlyList<UserModel> Users { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        var result = await unitOfWork.Tasks.GetPagedAsync(new TaskQueryParameters
        {
            Page = 1,
            PageSize = 100
        }, cancellationToken);

        Tasks = result.Data;
        Users = await unitOfWork.Users.GetAllAsync(cancellationToken);
    }
}

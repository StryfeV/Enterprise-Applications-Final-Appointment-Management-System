using AppointmentManagementSystem.Backend.AppointmentApp.API.Contracts;
using AppointmentManagementSystem.Backend.AppointmentApp.API.Models;
using AppointmentManagementSystem.Backend.AppointmentApp.API.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AppointmentManagementSystem.Frontend.AppointmentApp.Web.Pages.Admin;

// Admin tasks/appointments
public class TasksModel(IUnitOfWork unitOfWork) : PageModel
{
    [BindProperty(Name = "page", SupportsGet = true)] public int PageNumber { get; set; } = 1;
    [BindProperty(SupportsGet = true)] public AppointmentModel.Status? Status { get; set; }
    [BindProperty(SupportsGet = true)] public int? AssignedTo { get; set; }
    [BindProperty(SupportsGet = true)] public string? Search { get; set; }
    [BindProperty(SupportsGet = true)] public string Sort { get; set; } = "updated";
    public IReadOnlyList<AppointmentModel> Tasks { get; private set; } = [];
    public IReadOnlyList<UserModel> Users { get; private set; } = [];
    public int TotalCount { get; private set; }
    public int PageSize => 100;

    // Get tasks 
    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        var result = await unitOfWork.Tasks.GetPagedAsync(new TaskQueryParameters
        {
            Page = Math.Max(1, PageNumber),
            PageSize = PageSize,
            Status = Status,
            AssignedTo = AssignedTo,
            Search = Search
        }, cancellationToken);

        TotalCount = result.TotalCount;
        Tasks = Sort switch
        {
            "title" => result.Data.OrderBy(task => task.Title).ToList(),
            "start" => result.Data.OrderBy(task => task.StartDateTime).ToList(),
            "status" => result.Data.OrderBy(task => task.AppointmentStatus).ToList(),
            _ => result.Data.OrderByDescending(task => task.UpdatedAt).ToList()
        };
        Users = await unitOfWork.Users.GetAllAsync(cancellationToken);
    }
}

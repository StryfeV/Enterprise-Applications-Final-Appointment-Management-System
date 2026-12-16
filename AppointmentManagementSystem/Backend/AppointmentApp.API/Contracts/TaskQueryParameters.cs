using AppointmentManagementSystem.Backend.AppointmentApp.API.Models;
using System.ComponentModel.DataAnnotations;

namespace AppointmentManagementSystem.Backend.AppointmentApp.API.Contracts;

public sealed class TaskQueryParameters
{
    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 20;

    public AppointmentModel.Status? Status { get; set; }
    public int? AssignedTo { get; set; }
    public int? CreatedBy { get; set; }
    public string? Search { get; set; }
}

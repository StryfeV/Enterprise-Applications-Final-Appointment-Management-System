using AppointmentManagementSystem.Backend.AppointmentApp.API.Models;
using System.ComponentModel.DataAnnotations;

namespace AppointmentManagementSystem.Frontend.AppointmentApp.Web.Models;

// Sets task input model and sets input boundaries
public sealed class TaskFormInput
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Give this task a title.")]
    [StringLength(50, ErrorMessage = "Titles can ONLY be up to 50 characters.")]
    public string Title { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Descriptions can ONLY be up to 500 characters.")]
    public string? Description { get; set; }

    [Required]
    public AppointmentModel.Status Status { get; set; } = AppointmentModel.Status.Scheduled;

    [Required(ErrorMessage = "Choose an assignee.")]
    public int AssignedToId { get; set; }

    [Required(ErrorMessage = "Choose a reporter.")]
    public int CreatedById { get; set; }

    [DataType(DataType.DateTime)]
    public DateTime StartDateTime { get; set; } = DateTime.Now;

    [DataType(DataType.DateTime)]
    public DateTime EndDateTime { get; set; } = DateTime.Now.AddHours(1);
}

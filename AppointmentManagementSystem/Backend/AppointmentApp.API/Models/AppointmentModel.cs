using System.ComponentModel.DataAnnotations;

namespace AppointmentManagementSystem.Backend.AppointmentApp.API.Models
{
    public class AppointmentModel
    {
        // Unique Id for appointment
        public int Id { get; set; }

        // Title of the appointment
        [Required]
        [StringLength(50, ErrorMessage = "Title cannot be longer than 50 characters.")]
        public required string Title { get; set; }

        // Description of the appointment
        [Required]
        [StringLength(50, ErrorMessage = "Description cannot be longer than 50 characters.")]
        public string? Description { get; set; }

        // Workflow status used by the task board and task forms.
        public enum Status { Scheduled, InProgress, Review, Completed, Archived }

        public Status AppointmentStatus { get; set; }

        // Foreign key to UserModel (CreatedById)
        [Required]
        public int CreatedById { get; set; }

        public UserModel CreatedBy { get; set; } = null!;

        // Foreign key to UserModel (AssignedToId)
        [Required]
        public int AssignedToId { get; set; }

        public UserModel AssignedTo { get; set; } = null!;

        // Created at timestamp
        [Required]
        public DateTime CreatedAt { get; set; }

        // Updated at timestamp
        [Required]
        public DateTime UpdatedAt { get; set; }

        // Start date time
        [Required]
        public DateTime StartDateTime { get; set; }

        // End date time
        [Required]
        public DateTime EndDateTime { get; set; }
    }
}

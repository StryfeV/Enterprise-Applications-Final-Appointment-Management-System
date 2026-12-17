using System.ComponentModel.DataAnnotations;

namespace AppointmentManagementSystem.Backend.AppointmentApp.API.Models
{
    public class UserModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "Title cannot be longer than 50 characters.")]
        public required string Name { get; set; }

        // Has to be unique 
        [Required]
        [StringLength(50, ErrorMessage = "Description cannot be longer than 50 characters.")]
        public required string Email { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "Description cannot be longer than 50 characters.")]
        public required string Username { get; set; }

        // Password hash
        [Required]
        public required string PasswordHash { get; set; }

        // Roles: Admin & User
        [Required]
        public required string Role { get; set; }

        // Created at timestamp
        [Required]
        public DateTime CreatedAt { get; set; }

        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }

        public ICollection<AppointmentModel> CreatedAppointments { get; set; } = [];
        public ICollection<AppointmentModel> AssignedAppointments { get; set; } = [];
        public ICollection<NotificationModel> Notifications { get; set; } = [];
    }
}

using System.ComponentModel.DataAnnotations;

namespace AppointmentManagementSystem.Backend.AppointmentApp.API.Models
{
    // User model
    public class UserModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "Name cannot be longer than 50 characters.")]
        public required string Name { get; set; }

        // Has to be unique 
        [Required]
        [StringLength(50, ErrorMessage = "Email cannot be longer than 50 characters.")]
        public required string Email { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "User cannot be longer than 50 characters.")]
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

<<<<<<< HEAD
<<<<<<< HEAD
        // Gets and sets all ICollection models for createdappointments, assignedappointments, and notification (all things regarding users)
=======
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }

>>>>>>> 7ef98f2e779ce6cfdc84b1f9fdec8a5388625959
=======
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }

>>>>>>> origin/main
        public ICollection<AppointmentModel> CreatedAppointments { get; set; } = [];
        public ICollection<AppointmentModel> AssignedAppointments { get; set; } = [];
        public ICollection<NotificationModel> Notifications { get; set; } = [];
    }
}

using System.ComponentModel.DataAnnotations;

namespace AppointmentManagementSystem.Backend.AppointmentApp.API.Models
{
    public class UserModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "Title cannot be longer than 50 characters.")]
        public string Name { get; set; }

        // Has to be unique 
        [Required]
        [StringLength(50, ErrorMessage = "Description cannot be longer than 50 characters.")]
        public string Email { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "Description cannot be longer than 50 characters.")]
        public string Username { get; set; }

        // Password hash
        [Required]
        public int PasswordHash { get; set; }

        // Roles: Admin & User
        [Required]
        public string Role { get; set; }

        // Created at timestamp
        [Required]
        public DateTime CreatedAt { get; set; }
    }
}

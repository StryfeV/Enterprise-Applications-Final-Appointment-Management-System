using System.ComponentModel.DataAnnotations;

namespace AppointmentManagementSystem.Backend.AppointmentApp.API.Models
{
    // Notification model 
    public class NotificationModel
    {
        public int Id { get; set; }

        [Required]
        public int RecipientId { get; set; }

        public UserModel Recipient { get; set; } = null!;

        [Required]
        [StringLength(500)]
        public required string Message { get; set; }

        public bool IsRead { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }
    }
}

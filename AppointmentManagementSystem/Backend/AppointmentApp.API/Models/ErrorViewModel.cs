namespace AppointmentManagementSystem.Backend.AppointmentApp.API.Models
{
    // Default error view model
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}

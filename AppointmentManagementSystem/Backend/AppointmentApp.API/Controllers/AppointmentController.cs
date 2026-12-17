using AppointmentManagementSystem.Backend.AppointmentApp.API.Data;
using AppointmentManagementSystem.Backend.AppointmentApp.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

// Controller for managing appointments
namespace AppointmentManagementSystem.Backend.AppointmentApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentController(AppDbContext dbContext) : ControllerBase
    {
        // Gets all appoinments in order of their start date and time
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AppointmentModel>>> GetAppointments()
        {
            return Ok(await dbContext.Appointments
                .AsNoTracking()
                .OrderBy(appointment => appointment.StartDateTime)
                .ToListAsync());
        }

        // Gets appointments by their id
        [HttpGet("{id:int}")]
        public async Task<ActionResult<AppointmentModel>> GetAppointment(int id)
        {
            var appointment = await dbContext.Appointments
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.Id == id);

            return appointment is null ? NotFound() : Ok(appointment);
        }
        
        // Creates appointment
        [HttpPost]
        public async Task<ActionResult<AppointmentModel>> CreateAppointment(AppointmentModel appointment)
        {
            if (appointment.EndDateTime <= appointment.StartDateTime)
            {
                ModelState.AddModelError(nameof(appointment.EndDateTime), "EndDateTime must be after StartDateTime.");
                return ValidationProblem(ModelState);
            }

            // Gets appointment times (created and updated at)
            appointment.CreatedAt = DateTime.UtcNow;
            appointment.UpdatedAt = appointment.CreatedAt;
            dbContext.Appointments.Add(appointment);
            await dbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAppointment), new { id = appointment.Id }, appointment);
        }

        // Update appointment by id
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateAppointment(int id, AppointmentModel appointment)
        {
            if (id != appointment.Id)
            {
                return BadRequest("The route id must match the appointment id.");
            }

            if (appointment.EndDateTime <= appointment.StartDateTime)
            {
                ModelState.AddModelError(nameof(appointment.EndDateTime), "EndDateTime must be after StartDateTime.");
                return ValidationProblem(ModelState);
            }

            // Return the existing appointment data if not null
            var existingAppointment = await dbContext.Appointments.FindAsync(id);
            if (existingAppointment is null)
            {
                return NotFound();
            }

            existingAppointment.Title = appointment.Title;
            existingAppointment.Description = appointment.Description;
            existingAppointment.CreatedById = appointment.CreatedById;
            existingAppointment.AssignedToId = appointment.AssignedToId;
            existingAppointment.StartDateTime = appointment.StartDateTime;
            existingAppointment.EndDateTime = appointment.EndDateTime;
            existingAppointment.AppointmentStatus = appointment.AppointmentStatus;
            existingAppointment.UpdatedAt = DateTime.UtcNow;

            await dbContext.SaveChangesAsync();
            return NoContent();
        }

        // Delete appointment by id
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAppointment(int id)
        {
            var appointment = await dbContext.Appointments.FindAsync(id);
            if (appointment is null)
            {
                return NotFound();
            }

            dbContext.Appointments.Remove(appointment);
            await dbContext.SaveChangesAsync();
            return NoContent();
        }
    }
}

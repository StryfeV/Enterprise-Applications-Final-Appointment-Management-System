using AppointmentManagementSystem.Backend.AppointmentApp.API.Data;
using AppointmentManagementSystem.Backend.AppointmentApp.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AppointmentManagementSystem.Backend.AppointmentApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController(AppDbContext dbContext) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserModel>>> GetUsers()
        {
            return Ok(await dbContext.Users
                .AsNoTracking()
                .OrderBy(user => user.Name)
                .ToListAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<UserModel>> GetUser(int id)
        {
            var user = await dbContext.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.Id == id);

            return user is null ? NotFound() : Ok(user);
        }

        [HttpPost]
        public async Task<ActionResult<UserModel>> CreateUser(UserModel user)
        {
            if (await dbContext.Users.AnyAsync(item =>
                item.Email == user.Email || item.Username == user.Username))
            {
                return Conflict("Email and username must be unique.");
            }

            user.CreatedAt = DateTime.UtcNow;
            dbContext.Users.Add(user);
            await dbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateUser(int id, UserModel user)
        {
            if (id != user.Id)
            {
                return BadRequest("The route id must match the user id.");
            }

            var existingUser = await dbContext.Users.FindAsync(id);
            if (existingUser is null)
            {
                return NotFound();
            }

            if (await dbContext.Users.AnyAsync(item =>
                item.Id != id && (item.Email == user.Email || item.Username == user.Username)))
            {
                return Conflict("Email and username must be unique.");
            }

            existingUser.Name = user.Name;
            existingUser.Email = user.Email;
            existingUser.Username = user.Username;
            existingUser.PasswordHash = user.PasswordHash;
            existingUser.Role = user.Role;

            await dbContext.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await dbContext.Users.FindAsync(id);
            if (user is null)
            {
                return NotFound();
            }

            dbContext.Users.Remove(user);
            await dbContext.SaveChangesAsync();
            return NoContent();
        }
    }
}

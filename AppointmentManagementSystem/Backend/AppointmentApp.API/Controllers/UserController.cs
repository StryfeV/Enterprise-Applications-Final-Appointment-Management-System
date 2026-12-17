using AppointmentManagementSystem.Backend.AppointmentApp.API.Models;
using AppointmentManagementSystem.Backend.AppointmentApp.API.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppointmentManagementSystem.Backend.AppointmentApp.API.Controllers;

// Backend user controller
[ApiController]
[Authorize]
[Route("api/users")]
public class UserController(IUnitOfWork unitOfWork) : ControllerBase
{
    // Get users
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<UserModel>>> GetUsers(CancellationToken cancellationToken)
    {
        return Ok(await unitOfWork.Users.GetAllAsync(cancellationToken));
    }

    // Get users by id
    [HttpGet("{id:int}")]
    public async Task<ActionResult<UserModel>> GetUser(int id, CancellationToken cancellationToken)
    {
        var user = await unitOfWork.Users.GetByIdAsync(id, cancellationToken);
        return user is null ? NotFound() : Ok(user);
    }

    // Create users
    [HttpPost]
    public async Task<ActionResult<UserModel>> CreateUser(
        UserModel user,
        CancellationToken cancellationToken)
    {
        if (await unitOfWork.Users.ExistsByEmailOrUsernameAsync(
            user.Email, user.Username, cancellationToken: cancellationToken))
        {
            return Conflict("Email and username must be unique.");
        }

        user.CreatedAt = DateTime.UtcNow;
        await unitOfWork.Users.AddAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
    }

    // Update user by id
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateUser(
        int id,
        UserModel user,
        CancellationToken cancellationToken)
    {
        if (id != user.Id)
        {
            return BadRequest("The route id must match the user id.");
        }

        var existingUser = await unitOfWork.Users.GetByIdAsync(id, cancellationToken);
        if (existingUser is null)
        {
            return NotFound();
        }

        // Throws error if username or email overlap with existing data
        if (await unitOfWork.Users.ExistsByEmailOrUsernameAsync(
            user.Email, user.Username, id, cancellationToken))
        {
            return Conflict("Email and username must be unique.");
        }

        // User model
        existingUser.Name = user.Name;
        existingUser.Email = user.Email;
        existingUser.Username = user.Username;
        existingUser.PasswordHash = user.PasswordHash;
        existingUser.Role = user.Role;

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    // Delete user by id
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteUser(int id, CancellationToken cancellationToken)
    {
        var user = await unitOfWork.Users.GetByIdAsync(id, cancellationToken);
        if (user is null)
        {
            return NotFound();
        }

        unitOfWork.Users.Delete(user);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}
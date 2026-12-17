using AppointmentManagementSystem.Backend.AppointmentApp.API.Models;
using AppointmentManagementSystem.Backend.AppointmentApp.API.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppointmentManagementSystem.Backend.AppointmentApp.API.Controllers;

[ApiController]
[Authorize]
[Route("api/users")]
public class UserController(IUnitOfWork unitOfWork) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<UserModel>>> GetUsers(CancellationToken cancellationToken)
    {
        return Ok(await unitOfWork.Users.GetAllAsync(cancellationToken));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UserModel>> GetUser(int id, CancellationToken cancellationToken)
    {
        var user = await unitOfWork.Users.GetByIdAsync(id, cancellationToken);
        return user is null ? NotFound() : Ok(user);
    }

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

        if (await unitOfWork.Users.ExistsByEmailOrUsernameAsync(
            user.Email, user.Username, id, cancellationToken))
        {
            return Conflict("Email and username must be unique.");
        }

        existingUser.Name = user.Name;
        existingUser.Email = user.Email;
        existingUser.Username = user.Username;
        existingUser.PasswordHash = user.PasswordHash;
        existingUser.Role = user.Role;

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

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
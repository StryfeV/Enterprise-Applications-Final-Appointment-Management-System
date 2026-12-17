using AppointmentManagementSystem.Backend.AppointmentApp.API.Data;
using AppointmentManagementSystem.Backend.AppointmentApp.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AppointmentManagementSystem.Backend.AppointmentApp.API.Repositories;

// User repository that inherits from efrepository and user repository interface
public class UserRepository(AppDbContext dbContext) : EfRepository<UserModel>(dbContext), IUserRepository
{
    // Gets user email
    public Task<UserModel?> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        return DbContext.Users.AsNoTracking()
            .FirstOrDefaultAsync(user => user.Email == email, cancellationToken);
    }

    // Gets user name
    public Task<UserModel?> GetByUsernameAsync(
        string username,
        CancellationToken cancellationToken = default)
    {
        return DbContext.Users.AsNoTracking()
            .FirstOrDefaultAsync(user => user.Username == username, cancellationToken);
    }

<<<<<<< HEAD
<<<<<<< HEAD
    // Checks if user exists by email or username
=======
=======
>>>>>>> origin/main
    public Task<UserModel?> GetByRefreshTokenAsync(
        string refreshToken,
        CancellationToken cancellationToken = default)
    {
        return DbContext.Users
            .FirstOrDefaultAsync(user => user.RefreshToken == refreshToken, cancellationToken);
    }

<<<<<<< HEAD
>>>>>>> 7ef98f2e779ce6cfdc84b1f9fdec8a5388625959
=======
>>>>>>> origin/main
    public Task<bool> ExistsByEmailOrUsernameAsync(
        string email,
        string username,
        int? excludingId = null,
        CancellationToken cancellationToken = default)
    {
        // Returns users from dbcontext and checks email, id, username, and cancellation token
        return DbContext.Users.AnyAsync(user =>
            (excludingId == null || user.Id != excludingId) &&
            (user.Email == email || user.Username == username), cancellationToken);
    }
}

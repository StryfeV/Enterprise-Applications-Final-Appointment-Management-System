using AppointmentManagementSystem.Backend.AppointmentApp.API.Data;
using AppointmentManagementSystem.Backend.AppointmentApp.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AppointmentManagementSystem.Backend.AppointmentApp.API.Repositories;

public class UserRepository(AppDbContext dbContext) : EfRepository<UserModel>(dbContext), IUserRepository
{
    public Task<UserModel?> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        return DbContext.Users.AsNoTracking()
            .FirstOrDefaultAsync(user => user.Email == email, cancellationToken);
    }

    public Task<UserModel?> GetByUsernameAsync(
        string username,
        CancellationToken cancellationToken = default)
    {
        return DbContext.Users.AsNoTracking()
            .FirstOrDefaultAsync(user => user.Username == username, cancellationToken);
    }

    public Task<UserModel?> GetByRefreshTokenAsync(
        string refreshToken,
        CancellationToken cancellationToken = default)
    {
        return DbContext.Users
            .FirstOrDefaultAsync(user => user.RefreshToken == refreshToken, cancellationToken);
    }

    public Task<bool> ExistsByEmailOrUsernameAsync(
        string email,
        string username,
        int? excludingId = null,
        CancellationToken cancellationToken = default)
    {
        return DbContext.Users.AnyAsync(user =>
            (excludingId == null || user.Id != excludingId) &&
            (user.Email == email || user.Username == username), cancellationToken);
    }
}

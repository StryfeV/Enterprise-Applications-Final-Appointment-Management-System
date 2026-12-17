using AppointmentManagementSystem.Backend.AppointmentApp.API.Models;

namespace AppointmentManagementSystem.Backend.AppointmentApp.API.Repositories;

public interface IUserRepository : IRepository<UserModel>
{
    Task<UserModel?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<UserModel?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default);
    Task<UserModel?> GetByRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default);
    Task<bool> ExistsByEmailOrUsernameAsync(
        string email,
        string username,
        int? excludingId = null,
        CancellationToken cancellationToken = default);
}

using AppointmentManagementSystem.Backend.AppointmentApp.API.Models;

namespace AppointmentManagementSystem.Backend.AppointmentApp.API.Repositories;

// Unit of work interface
public interface IUnitOfWork
{
    // 
    IRepository<NotificationModel> Notifications { get; }
    ITaskRepository Tasks { get; }
    IUserRepository Users { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task ExecuteInTransactionAsync(
        Func<CancellationToken, Task> operation,
        CancellationToken cancellationToken = default);
}

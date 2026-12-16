using AppointmentManagementSystem.Backend.AppointmentApp.API.Data;
using AppointmentManagementSystem.Backend.AppointmentApp.API.Models;

namespace AppointmentManagementSystem.Backend.AppointmentApp.API.Repositories;

public sealed class UnitOfWork(AppDbContext dbContext) : IUnitOfWork
{
    private ITaskRepository? _tasks;
    private IUserRepository? _users;
    private IRepository<NotificationModel>? _notifications;

    public ITaskRepository Tasks => _tasks ??= new TaskRepository(dbContext);
    public IUserRepository Users => _users ??= new UserRepository(dbContext);
    public IRepository<NotificationModel> Notifications =>
        _notifications ??= new EfRepository<NotificationModel>(dbContext);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task ExecuteInTransactionAsync(
        Func<CancellationToken, Task> operation,
        CancellationToken cancellationToken = default)
    {
        await operation(cancellationToken);
        await SaveChangesAsync(cancellationToken);
    }
}

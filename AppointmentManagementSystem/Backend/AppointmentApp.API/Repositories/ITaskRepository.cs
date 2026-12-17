using AppointmentManagementSystem.Backend.AppointmentApp.API.Models;
using AppointmentManagementSystem.Backend.AppointmentApp.API.Contracts;

namespace AppointmentManagementSystem.Backend.AppointmentApp.API.Repositories;

// Task repository interface that directly inherits from IRepo appointment models
public interface ITaskRepository : IRepository<AppointmentModel>
{
    // Gets paged result tasks
    Task<PagedResult<AppointmentModel>> GetPagedAsync(
        TaskQueryParameters parameters,
        CancellationToken cancellationToken = default);
}

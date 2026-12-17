using AppointmentManagementSystem.Backend.AppointmentApp.API.Models;
using AppointmentManagementSystem.Backend.AppointmentApp.API.Contracts;

namespace AppointmentManagementSystem.Backend.AppointmentApp.API.Repositories;

public interface ITaskRepository : IRepository<AppointmentModel>
{
    Task<PagedResult<AppointmentModel>> GetPagedAsync(
        TaskQueryParameters parameters,
        CancellationToken cancellationToken = default);
}

using AppointmentManagementSystem.Backend.AppointmentApp.API.Contracts;
using AppointmentManagementSystem.Backend.AppointmentApp.API.Data;
using AppointmentManagementSystem.Backend.AppointmentApp.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AppointmentManagementSystem.Backend.AppointmentApp.API.Repositories;

// Task repository that inherits from ef repository and dbcontext
public class TaskRepository(AppDbContext dbContext) : EfRepository<AppointmentModel>(dbContext), ITaskRepository
{
    // Get paged result for appointment model
    public async Task<PagedResult<AppointmentModel>> GetPagedAsync(
        TaskQueryParameters parameters,
        CancellationToken cancellationToken = default)
    {
        // Queries dbcontext appointments
        var query = DbContext.Appointments
            .AsNoTracking()
            .Include(task => task.CreatedBy)
            .Include(task => task.AssignedTo)
            .AsQueryable();

        // Giant if statement checking appointment details
        if (parameters.Status.HasValue)
        {
            query = query.Where(task => task.AppointmentStatus == parameters.Status.Value);
        }

        if (parameters.AssignedTo.HasValue)
        {
            query = query.Where(task => task.AssignedToId == parameters.AssignedTo.Value);
        }

        if (parameters.CreatedBy.HasValue)
        {
            query = query.Where(task => task.CreatedById == parameters.CreatedBy.Value);
        }

        if (!string.IsNullOrWhiteSpace(parameters.Search))
        {
            var search = parameters.Search.Trim();
            query = query.Where(task =>
                task.Title.Contains(search) || (task.Description ?? string.Empty).Contains(search));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(task => task.StartDateTime)
            .Skip((parameters.Page - 1) * parameters.PageSize)
            .Take(parameters.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<AppointmentModel>(
            items,
            parameters.Page,
            parameters.PageSize,
            totalCount);
    }
}

namespace AppointmentManagementSystem.Backend.AppointmentApp.API.Contracts;

public sealed record PagedResult<T>(
    IReadOnlyList<T> Data,
    int Page,
    int PageSize,
    int TotalCount);

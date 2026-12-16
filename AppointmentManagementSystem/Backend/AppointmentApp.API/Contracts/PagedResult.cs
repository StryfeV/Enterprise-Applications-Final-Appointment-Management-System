namespace AppointmentManagementSystem.Backend.AppointmentApp.API.Contracts;

// Paged result record for paginated responses
public sealed record PagedResult<T>(
    IReadOnlyList<T> Data,
    int Page,
    int PageSize,
    int TotalCount);

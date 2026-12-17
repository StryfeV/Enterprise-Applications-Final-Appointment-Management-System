using Microsoft.Extensions.Caching.Memory;

namespace AppointmentManagementSystem.Backend.AppointmentApp.API.Services;

public interface IAppointmentCacheService
{
    bool TryGet<T>(int id, out T? value);
    void Set<T>(int id, T value);
    void Remove(int id);
}

public class AppointmentCacheService : IAppointmentCacheService
{
    private readonly IMemoryCache _memoryCache;
    private readonly TimeSpan _cacheDuration;

    public AppointmentCacheService(IMemoryCache memoryCache, IConfiguration configuration)
    {
        _memoryCache = memoryCache;
        var minutes = int.TryParse(configuration["Cache:AppointmentMinutes"], out var mins) && mins > 0
            ? mins
            : 5;
        _cacheDuration = TimeSpan.FromMinutes(minutes);
    }

    private static string GetKey(int id) => $"appt_{id}";

    public bool TryGet<T>(int id, out T? value)
    {
        return _memoryCache.TryGetValue(GetKey(id), out value);
    }

    public void Set<T>(int id, T value)
    {
        _memoryCache.Set(GetKey(id), value, _cacheDuration);
    }

    public void Remove(int id)
    {
        _memoryCache.Remove(GetKey(id));
    }
}

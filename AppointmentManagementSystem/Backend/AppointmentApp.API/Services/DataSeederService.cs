using AppointmentManagementSystem.Backend.AppointmentApp.API.Data;
using AppointmentManagementSystem.Backend.AppointmentApp.API.Models;

namespace AppointmentManagementSystem.Backend.AppointmentApp.API.Services;

public interface IDataSeeder
{
    Task SeedAsync(CancellationToken cancellationToken = default);
}

public class DataSeederService : IDataSeeder
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<DataSeederService> _logger;

    public DataSeederService(IServiceProvider serviceProvider, ILogger<DataSeederService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        using var scope = _serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        // Check if data already exists
        if (dbContext.Users.Any())
        {
            _logger.LogInformation("Database already seeded, skipping.");
            return;
        }

        try
        {
            var adminEmail = "admin@appointmentapp.com";
            var adminUser = new UserModel
            {
                Name = "Admin User",
                Email = adminEmail,
                Username = "admin",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                Role = "Admin",
                CreatedAt = DateTime.UtcNow
            };

            var regularUsers = new[]
            {
                new UserModel
                {
                    Name = "John Doe",
                    Email = "john@appointmentapp.com",
                    Username = "johndoe",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("User@123"),
                    Role = "User",
                    CreatedAt = DateTime.UtcNow
                },
                new UserModel
                {
                    Name = "Jane Smith",
                    Email = "jane@appointmentapp.com",
                    Username = "janesmith",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("User@123"),
                    Role = "User",
                    CreatedAt = DateTime.UtcNow
                },
                new UserModel
                {
                    Name = "Bob Johnson",
                    Email = "bob@appointmentapp.com",
                    Username = "bobjohnson",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("User@123"),
                    Role = "User",
                    CreatedAt = DateTime.UtcNow
                },
                new UserModel
                {
                    Name = "Alice Williams",
                    Email = "alice@appointmentapp.com",
                    Username = "alicewilliams",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("User@123"),
                    Role = "User",
                    CreatedAt = DateTime.UtcNow
                }
            };

            await dbContext.Users.AddAsync(adminUser, cancellationToken);
            await dbContext.Users.AddRangeAsync(regularUsers, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Database seeded successfully with 1 admin and 4 regular users.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while seeding the database.");
            throw;
        }
    }
}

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
    private readonly IConfiguration _configuration;
    private readonly ILogger<DataSeederService> _logger;

    public DataSeederService(
        IServiceProvider serviceProvider,
        IConfiguration configuration,
        ILogger<DataSeederService> logger)
    {
        _serviceProvider = serviceProvider;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        using var scope = _serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        try
        {
            if (!dbContext.Users.Any())
            {
                var configuredAdminEmail = _configuration["Seed:AdminEmail"];
                var adminEmail = string.IsNullOrWhiteSpace(configuredAdminEmail)
                    ? "admin@appointmentapp.com"
                    : configuredAdminEmail;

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
            else
            {
                _logger.LogInformation("Users already seeded, skipping user seed.");
            }

            if (!dbContext.Appointments.Any())
            {
                var users = dbContext.Users.OrderBy(u => u.Id).ToList();
                if (users.Count > 0)
                {
                    var admin = users.FirstOrDefault(u => u.Role == "Admin") ?? users[0];
                    var user1 = users.Count > 1 ? users[1] : admin;
                    var user2 = users.Count > 2 ? users[2] : admin;
                    var user3 = users.Count > 3 ? users[3] : user1;
                    var now = DateTime.UtcNow;

                    var sampleAppointments = new[]
                    {
                        new AppointmentModel
                        {
                            Title = "Project Kickoff Meeting",
                            Description = "Discuss project timeline and deliverables.",
                            AppointmentStatus = AppointmentModel.Status.Scheduled,
                            CreatedById = admin.Id,
                            AssignedToId = user1.Id,
                            StartDateTime = now.AddHours(2),
                            EndDateTime = now.AddHours(3),
                            CreatedAt = now,
                            UpdatedAt = now
                        },
                        new AppointmentModel
                        {
                            Title = "API Security Review",
                            Description = "Review JWT claims and role checks.",
                            AppointmentStatus = AppointmentModel.Status.InProgress,
                            CreatedById = admin.Id,
                            AssignedToId = user2.Id,
                            StartDateTime = now.AddHours(4),
                            EndDateTime = now.AddHours(5),
                            CreatedAt = now,
                            UpdatedAt = now
                        },
                        new AppointmentModel
                        {
                            Title = "UI Layout Check",
                            Description = "Verify Kanban board on mobile screens.",
                            AppointmentStatus = AppointmentModel.Status.Review,
                            CreatedById = user1.Id,
                            AssignedToId = user3.Id,
                            StartDateTime = now.AddDays(1),
                            EndDateTime = now.AddDays(1).AddHours(1),
                            CreatedAt = now,
                            UpdatedAt = now
                        },
                        new AppointmentModel
                        {
                            Title = "Database Setup",
                            Description = "Configure in-memory EF Core context.",
                            AppointmentStatus = AppointmentModel.Status.Completed,
                            CreatedById = admin.Id,
                            AssignedToId = user1.Id,
                            StartDateTime = now.AddDays(-1),
                            EndDateTime = now.AddDays(-1).AddHours(1),
                            CreatedAt = now.AddDays(-1),
                            UpdatedAt = now.AddHours(-1)
                        }
                    };

                    await dbContext.Appointments.AddRangeAsync(sampleAppointments, cancellationToken);
                    await dbContext.SaveChangesAsync(cancellationToken);

                    _logger.LogInformation("Seeded {Count} sample appointments.", sampleAppointments.Length);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while seeding the database.");
            throw;
        }
    }
}

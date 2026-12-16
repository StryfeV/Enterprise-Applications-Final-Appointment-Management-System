using AppointmentManagementSystem.Backend.AppointmentApp.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AppointmentManagementSystem.Backend.AppointmentApp.API.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<AppointmentModel> Appointments => Set<AppointmentModel>();
    public DbSet<UserModel> Users => Set<UserModel>();
    public DbSet<NotificationModel> Notifications => Set<NotificationModel>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserModel>()
            .HasIndex(user => user.Email)
            .IsUnique();

        modelBuilder.Entity<UserModel>()
            .HasIndex(user => user.Username)
            .IsUnique();

        modelBuilder.Entity<AppointmentModel>()
            .Property(appointment => appointment.AppointmentStatus)
            .HasConversion<string>();
    }
}

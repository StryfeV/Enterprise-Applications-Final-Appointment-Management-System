using AppointmentManagementSystem.Backend.AppointmentApp.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AppointmentManagementSystem.Backend.AppointmentApp.API.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    // Initalizing dbset for appointments, users, and notifications
    public DbSet<AppointmentModel> Appointments => Set<AppointmentModel>();
    public DbSet<UserModel> Users => Set<UserModel>();
    public DbSet<NotificationModel> Notifications => Set<NotificationModel>();

    // Creates model for each entity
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

        modelBuilder.Entity<AppointmentModel>()
            .HasOne(appointment => appointment.CreatedBy)
            .WithMany(user => user.CreatedAppointments)
            .HasForeignKey(appointment => appointment.CreatedById)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<AppointmentModel>()
            .HasOne(appointment => appointment.AssignedTo)
            .WithMany(user => user.AssignedAppointments)
            .HasForeignKey(appointment => appointment.AssignedToId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<NotificationModel>()
            .HasOne(notification => notification.Recipient)
            .WithMany(user => user.Notifications)
            .HasForeignKey(notification => notification.RecipientId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

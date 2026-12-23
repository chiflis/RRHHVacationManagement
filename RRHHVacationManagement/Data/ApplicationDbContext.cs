using Microsoft.EntityFrameworkCore;
using RRHHVacationManagement.Models;

namespace RRHHVacationManagement.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employees => Set<Employee>();

        public DbSet<VacationRequest> VacationRequests
            => Set<VacationRequest>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Employee configuration
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.HasIndex(e => e.Email)
                    .IsUnique();

                entity.Property(e => e.PasswordHash)
                    .IsRequired();

                entity.Property(e => e.Role)
                    .IsRequired()
                    .HasMaxLength(20)
                    .HasDefaultValue("Employee");

                entity.Property(e => e.AvailableVacationDays)
                    .HasDefaultValue(12);

                entity.Property(e => e.RowVersion)
                    .IsRowVersion();
            });

            // Vacation request configuration
            modelBuilder.Entity<VacationRequest>(entity =>
            {
                entity.HasKey(v => v.Id);

                entity.Property(v => v.Status)
                    .IsRequired()
                    .HasMaxLength(20)
                    .HasDefaultValue("Pending");

                entity.Property(v => v.Reason)
                    .HasMaxLength(500);

                // Employee who created the request
                entity.HasOne(v => v.Employee)
                    .WithMany(e => e.VacationRequests)
                    .HasForeignKey(v => v.EmployeeId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Manager who processed the request
                entity.HasOne(v => v.Manager)
                    .WithMany()
                    .HasForeignKey(v => v.ManagerId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Index for filtering requests by status
                entity.HasIndex(v => v.Status);

                //managers control
                entity.Property(v => v.RowVersion)
                    .IsRowVersion();
            });
        }
    }
}

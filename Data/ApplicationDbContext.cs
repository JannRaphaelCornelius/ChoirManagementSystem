using ChoirManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace ChoirManagementSystem.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Member> Members => Set<Member>();
    public DbSet<Schedule> Schedules => Set<Schedule>();
    public DbSet<AttendanceRecord> AttendanceRecords => Set<AttendanceRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Member>()
            .HasIndex(m => m.NIM)
            .IsUnique();
    }
}
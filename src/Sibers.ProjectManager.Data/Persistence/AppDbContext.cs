using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Sibers.ProjectManager.Data.Entities;

namespace Sibers.ProjectManager.Data.Persistence;

public sealed class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ProjectEmployee> ProjectEmployees => Set<ProjectEmployee>();
    public DbSet<ProjectDocument> ProjectDocuments => Set<ProjectDocument>();
    public DbSet<ProjectTask> ProjectTasks => Set<ProjectTask>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ApplicationUser>(entity =>
        {
            entity.HasOne(u => u.Employee)
                .WithOne()
                .HasForeignKey<ApplicationUser>(u => u.EmployeeId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasIndex(e => e.Email).IsUnique();
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasOne(p => p.ProjectManager)
                .WithMany(e => e.ManagedProjects)
                .HasForeignKey(p => p.ProjectManagerId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<ProjectEmployee>(entity =>
        {
            entity.HasKey(x => new { x.ProjectId, x.EmployeeId });

            entity.HasOne(x => x.Project)
                .WithMany(p => p.ProjectEmployees)
                .HasForeignKey(x => x.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Employee)
                .WithMany(e => e.ProjectEmployees)
                .HasForeignKey(x => x.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ProjectDocument>(entity =>
        {
            entity.HasIndex(d => new { d.ProjectId, d.StoredFileName }).IsUnique();
        });

        modelBuilder.Entity<ProjectTask>(entity =>
        {
            entity.HasOne(t => t.AuthorEmployee)
                .WithMany(e => e.AuthoredTasks)
                .HasForeignKey(t => t.AuthorEmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(t => t.ExecutorEmployee)
                .WithMany(e => e.ExecutingTasks)
                .HasForeignKey(t => t.ExecutorEmployeeId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}


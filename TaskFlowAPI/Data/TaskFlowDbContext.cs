using Microsoft.EntityFrameworkCore;
using TaskFlowAPI.Entities;

namespace TaskFlowAPI.Data;

public class TaskFlowDbContext : DbContext
{
    public TaskFlowDbContext(DbContextOptions<TaskFlowDbContext> options) : base(options)
    {
    }

    public DbSet<TaskEntity> Tasks => Set<TaskEntity>();

    public DbSet<ProjectEntity> Projects => Set<ProjectEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ProjectEntity>(entity =>
        {
            entity.ToTable("Projects");
            entity.HasKey(project => project.Id);
            entity.Property(project => project.Name)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(project => project.Description)
                .HasMaxLength(1000);
        });

        modelBuilder.Entity<TaskEntity>(entity =>
        {
            entity.ToTable("Tasks");
            entity.HasKey(task => task.Id);
            entity.Property(task => task.Title)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(task => task.Description)
                .HasMaxLength(2000);

            entity.Property(task => task.Priority)
                .HasDefaultValue(0);

            entity.Property(task => task.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(task => task.Project)
                .WithMany(project => project.Tasks)
                .HasForeignKey(task => task.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(task => task.Title);
            entity.HasIndex(task => task.Priority);
        });

        // Seed baseline data to make local testing easier.
        modelBuilder.Entity<ProjectEntity>().HasData(
            new ProjectEntity
            {
                Id = 1,
                Name = "Sample Project",
                Description = "Seed data used during the course. Feel free to replace after Week 4."
            }
        );

        modelBuilder.Entity<TaskEntity>().HasData(
            new TaskEntity
            {
                Id = 1,
                Title = "Wireframe onboarding flow",
                Description = "Starter task included for Week 2 naming refactor.",
                Priority = 1,
                ProjectId = 1,
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new TaskEntity
            {
                Id = 2,
                Title = "Interview stakeholders",
                Description = "Use this to practice refactoring and testing.",
                Priority = 2,
                ProjectId = 1,
                CreatedAt = new DateTime(2024, 1, 2, 0, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}

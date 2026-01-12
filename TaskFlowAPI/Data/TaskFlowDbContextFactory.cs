using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TaskFlowAPI.Data;

/// <summary>
/// Design-time factory for creating TaskFlowDbContext instances.
/// This is used by EF Core tools (like dotnet ef) to create the DbContext
/// without needing to run the entire application.
/// </summary>
public class TaskFlowDbContextFactory : IDesignTimeDbContextFactory<TaskFlowDbContext>
{
    public TaskFlowDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<TaskFlowDbContext>();
        
        // Use SQLite with the same connection string as your app
        optionsBuilder.UseSqlite("Data Source=taskflow.db");
        
        return new TaskFlowDbContext(optionsBuilder.Options);
    }
}
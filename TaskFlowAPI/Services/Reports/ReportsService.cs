using Microsoft.Extensions.Logging; 
using TaskFlowAPI.DTOs.Requests; 
using TaskFlowAPI.DTOs.Responses; 
using TaskFlowAPI.Entities; 
using TaskFlowAPI.Repositories.Interfaces; 
using TaskFlowAPI.Services.Interfaces; 
using System.Linq;

namespace TaskFlowAPI.Services.Reports;

public class ReportsService : IReportsService
{
    private readonly ILogger<ReportsService> _logger;


    // bring in reports repo interface
    // bring in logging
    public ReportsService(ILogger<ReportsService> logger)
    {
        _logger = logger;
        //constructor
    }

    public ProjectSummaryDto GenerateReport(int projectId, List<TaskDto> tasks)
    {
        List<TaskDto> completedTasks = FilterTasks(tasks, t => t.IsCompleted == true);
        return new ProjectSummaryDto
            {
                Id = projectId,
                Name = $"Project {projectId}",
                TotalTasks = CalculateTotal(tasks),
                CompletedTasks = CalculateTotal(completedTasks),
                PercentageComplete = CalculatePercentComplete(completedTasks, tasks),
                OverdueTasks = CountOverdueTasks(tasks),
                HighPriorityTasks = CalculateTotal(FilterTasks(tasks, t => t.Priority == 1)),
                NextUpcomingDeadline = GetNextDueDate(tasks)
            };          
    }

    private int CalculateTotal(List<TaskDto> tasks)
    {
        return tasks.Count;
    }

    private decimal CalculatePercentComplete(List<TaskDto> completedTasks, List<TaskDto> tasks)
    {
        decimal percentageComplete = Math.Round((decimal)completedTasks.Count / tasks.Count * 100, 2);
        return percentageComplete;
    }

    private int CountOverdueTasks(List<TaskDto> tasks)
    {
        // This could definitely still be better
        var overdueTasks = new List<TaskDto>();
        var now = DateTime.UtcNow;
        foreach (var task in tasks)
        {
            if (!task.IsCompleted && task.DueDate < now)
            {
                overdueTasks.Add(task);
            }
        }
        return overdueTasks.Count();
    }

    private DateTime? GetNextDueDate(List<TaskDto> tasks)
    {
        return tasks
            .Where(t => !t.IsCompleted && t.DueDate.HasValue)
            .MinBy(t => t.DueDate)?
            .DueDate;
    }

    private List<TaskDto> FilterTasks(List<TaskDto> tasks, Func<TaskDto, bool> filter)
    {
        return tasks.Where(filter).ToList();
    }
    
    public bool ValidateProjectId(int projectId)
    {
        if (projectId <= 0)
            {
                throw new Exception("Invalid project ID.");
            }
        return true;
    }

}
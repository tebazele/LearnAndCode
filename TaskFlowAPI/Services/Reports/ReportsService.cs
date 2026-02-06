using Microsoft.Extensions.Logging; 
using TaskFlowAPI.DTOs.Requests; 
using TaskFlowAPI.DTOs.Responses; 
using TaskFlowAPI.Entities; 
using TaskFlowAPI.Repositories.Interfaces; 
using TaskFlowAPI.Services.Interfaces; 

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

    public ProjectSummaryDto GenerateReport()
    {
        throw new NotImplementedException("working on it");
    }

    public int CalculateTotal(List<TaskDto> tasks)
    {
        return tasks.Count;
    }

    public decimal CalculatePercentComplete(List<TaskDto> tasks)
    {
        int completedTasks = this.FilterTasks(tasks, t => t.IsCompleted == true).Count;
        decimal percentageComplete = 0;
        percentageComplete = (decimal)completedTasks / tasks.Count * 100;
        return percentageComplete;
    }

    public List<TaskDto> FilterTasks(List<TaskDto> tasks, Func<Task, bool> filter)
    {
        return tasks.Where(filter).ToList();
    }
    // filter tasks (move filtering to own class)
    // turn tasks into Task DTO objects
    // count tasks
    // generate project summary DTO


}
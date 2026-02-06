using TaskFlowAPI.DTOs.Requests;
using TaskFlowAPI.DTOs.Responses;

namespace TaskFlowAPI.Services.Interfaces;

public interface IReportsService
{
    ProjectSummaryDto GenerateReport(int projectId, List<TaskDto> tasks);

    int CalculateTotal(List<TaskDto> tasks);

    decimal CalculatePercentComplete(List<TaskDto> completedTasks, List<TaskDto> tasks);

    int CountOverdueTasks(List<TaskDto> tasks);

    DateTime? GetNextDueDate(List<TaskDto> tasks);

    List<TaskDto> FilterTasks(List<TaskDto> tasks, Func<TaskDto, bool> filter);

    bool ValidateProjectId(int projectId);
}
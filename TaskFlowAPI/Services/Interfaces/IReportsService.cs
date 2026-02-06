using TaskFlowAPI.DTOs.Requests;
using TaskFlowAPI.DTOs.Responses;

namespace TaskFlowAPI.Services.Interfaces;

public interface IReportsService
{
    ProjectSummaryDto GenerateReport();

    int CalculateTotal(List<TaskDto> tasks);

    int CalculatePercentComplete(List<TaskDto> tasks);

    List<TaskDto> FilterTasks(List<TaskDto> tasks, Func<Task, bool> filter);
}
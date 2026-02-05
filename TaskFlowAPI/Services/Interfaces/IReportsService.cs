using TaskFlowAPI.DTOs.Requests;
using TaskFlowAPI.DTOs.Responses;

namespace TaskFlowAPI.Services.Interfaces;

public interface IReportsService
{
    ProjectSummaryDto GenerateReport();

    int CalculateTotal();

    int CalculatePercentComplete();

    List<TaskDto> FilterTasks(List<TaskDto> tasks, Func<Task, bool> filter);
}
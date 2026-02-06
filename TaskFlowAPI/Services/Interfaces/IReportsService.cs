using TaskFlowAPI.DTOs.Requests;
using TaskFlowAPI.DTOs.Responses;

namespace TaskFlowAPI.Services.Interfaces;

public interface IReportsService
{
    ProjectSummaryDto GenerateReport(int projectId, List<TaskDto> tasks);

    bool ValidateProjectId(int projectId);
}
using TaskFlowAPI.DTOs.Requests;
using TaskFlowAPI.DTOs.Responses;

namespace TaskFlowAPI.Services.Interfaces;

// WEEK 2: These names are intentionally terrible. Fix them all.
public interface ITaskService
{
    Task<List<TaskDto>> GetAll(CancellationToken cancellationToken = default); // TODO: Rename to reveal intent.

    Task<TaskDto?> Get(int id, CancellationToken cancellationToken = default); // TODO: Rename arguments too.

    Task<TaskDto> Add(CreateTaskRequest request, CancellationToken cancellationToken = default); // TODO: Rename.

    // TODO Week 3: Introduce Update/Delete method signatures with GOOD names.
}

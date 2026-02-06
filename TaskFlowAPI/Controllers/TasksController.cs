using Microsoft.AspNetCore.Mvc; 
using TaskFlowAPI.DTOs.Requests; 
using TaskFlowAPI.Services.Interfaces; 

namespace TaskFlowAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase 
{
    private readonly ITaskService _taskService; 
    public TasksController(ITaskService taskService) 
    {
        _taskService = taskService;
    }

    [HttpGet]
    public async Task<IActionResult> GetTasks(CancellationToken cancellationToken)
    {
        var tasks = await _taskService.GetAll(cancellationToken); 
        return Ok(tasks);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetOne(int id, CancellationToken cancellationToken)
    {
        var task = await _taskService.GetOne(id, cancellationToken);
        if (task == null)
        {
            return NotFound();
        }
        return Ok(task);
    }

    [HttpPost]
    public async Task<IActionResult> CreateTask([FromBody] CreateTaskRequest createTaskRequest, CancellationToken cancellationToken)
    {
        if (createTaskRequest == null)
        {
            return BadRequest("request body required");
        }
        var taskDto = await _taskService.CreateTask(createTaskRequest, cancellationToken);
        return CreatedAtAction(nameof(GetOne), new { id = taskDto.Id }, taskDto);
    }

    // WEEK 4 TODO: Add UpdateTask and DeleteTask action methods
    //
    // UpdateTask:
    //   - Attribute: [HttpPut("{id}")]
    //   - Method name: UpdateTask
    //   - Parameters: int id, [FromBody] UpdateTaskRequest request, CancellationToken cancellationToken
    //   - Call: await _taskService.UpdateTaskAsync(id, request, cancellationToken)
    //   - Return: NoContent() for HTTP 204 status
    
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTaskAsync(int id, [FromBody] CreateTaskRequest updatedTaskBody, CancellationToken cancellationToken)
    {
        bool taskUpdated = await _taskService.UpdateTaskAsync(id, updatedTaskBody);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTaskAsync(int id, CancellationToken cancellationToken)
    {
        int returnedId = await _taskService.DeleteTaskAsync(id);
        return NoContent();
    }
    // DeleteTask:
    //   - Attribute: [HttpDelete("{id}")]
    //   - Method name: DeleteTask
    //   - Parameters: int id, CancellationToken cancellationToken
    //   - Call: await _taskService.DeleteTaskAsync(id, cancellationToken)
    //   - Return: NoContent() for HTTP 204 status (idempotent operation)
    //
    // Both methods should follow the same async/await pattern as the Create method above.
    // After adding, check Swagger UI - you should see PUT /api/tasks/{id} and DELETE /api/tasks/{id} endpoints.
}
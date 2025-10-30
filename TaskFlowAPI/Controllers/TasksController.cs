using Microsoft.AspNetCore.Mvc;
using TaskFlowAPI.DTOs.Requests;
using TaskFlowAPI.Services.Interfaces;

namespace TaskFlowAPI.Controllers;

// WEEK 2 ASSIGNMENT: Meaningful Names
//
// This controller WORKS but has TERRIBLE names.
// Your job (Week 2): Refactor EVERY name following Clean Code Chapter 2 principles.
//
// Problems to fix (there are many!):
// 1. Abbreviations: svc, s, t, dt, req
// 2. Unclear method names: Get(), GetOne(), Add()
// 3. Single-letter variables: t, s, dt
// 4. Inconsistent naming style
// 5. Non-descriptive parameter names
//
// Success criteria:
// - Every name reveals intention without comments
// - No abbreviations (except standard: HTTP, API, ID, DTO)
// - Method names are verb phrases (GetAllTasks, not Get)
// - Parameter names explain what they hold (taskId, request)
//
// Time estimate: 50 minutes
// - Identify all bad names: 10 min
// - Refactor controller: 30 min
// - Refactor service interface: 10 min
//
// When done: Run tests (dotnet test) - they should still pass!

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ITaskService svc; // TODO: Fix this name!

    public TasksController(ITaskService s) // TODO: Fix this name!
    {
        svc = s;
    }

    // TODO: Get what? All tasks? Be specific!
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken ct)
    {
        var t = await svc.GetAll(ct); // TODO: Fix the variable and method names.
        return Ok(t);
    }

    // TODO: GetOne? Why not GetTaskById?
    [HttpGet("{id}")]
    public async Task<IActionResult> GetOne(int id, CancellationToken ct)
    {
        var t = await svc.Get(id, ct); // TODO: Again with t!
        if (t == null)
        {
            return NotFound();
        }

        return Ok(t);
    }

    // TODO: Add? Add what? CreateTask is clearer.
    [HttpPost]
    public async Task<IActionResult> Add([FromBody] CreateTaskRequest req, CancellationToken ct)
    {
        if (req == null)
        {
            return BadRequest("request body required");
        }

        var dt = await svc.Add(req, ct); // TODO: Name this properly.
        return CreatedAtAction(nameof(GetOne), new { id = dt.Id }, dt);
    }

    // TODO Week 3 Assignment - Add UPDATE and DELETE methods with GOOD names from the start.
}

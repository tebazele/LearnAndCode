// The current `GenerateProjectSummaryReport` method is responsible for:
// 1.  Validating the input `projectId`.
// 2.  Fetching all tasks. 
// 3.  Filtering tasks for the specified project.
// 4.  Calculating statistics (total tasks, completed tasks, percentage complete).
// 5.  Identifying overdue tasks.
// 6.  Identifying high-priority tasks.
// 7.  Finding the next upcoming deadline.
// 8.  Assembling the final `ProjectSummaryDto` response.

// This is a classic example of a function that does more than one thing.
// Refactor the `GenerateProjectSummaryReport` method by extracting its various responsibilities into several small, well-named private helper methods. The final `GenerateProjectSummaryReport` method should be short and easy to read, delegating all the work to the helper methods you create.
// You should be able to extract at least **five** distinct helper methods.

using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TaskFlowAPI.DTOs.Responses;
using TaskFlowAPI.Entities;
using TaskFlowAPI.Services.Interfaces;

namespace TaskFlowAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly ITaskService _taskService;
        private readonly IReportsService _reportsService;

        public ReportsController(ITaskService taskService, IReportsService reportsService)
        {
            _taskService = taskService;
            _reportsService = reportsService;
        }

        [HttpGet("project-summary/{projectId}")]
        public async Task<IActionResult> GenerateProjectSummaryReport(int projectId, string filter, CancellationToken cancellationToken)
        {
            try
            {
                _reportsService.ValidateProjectId(projectId);
                List<TaskDto> tasks = await _taskService.GetFilteredTasks(projectId, filter, new CancellationToken());

                ProjectSummaryDto summary = _reportsService.GenerateReport(projectId, tasks);
                //Honestly not sure what this is doing, so leaving it in until week 22
                // TODO Week 22: Fix fire-and-forget. Discarding tasks can lose exceptions and makes completion non-deterministic.
                _ = SimulateAuditLogWriteAsync(projectId, cancellationToken);

                return Ok(summary);
                
            }
            catch (Exception e)
            {
                
                return BadRequest(e.Message);
            }

            

            // TODO Week 22: Fix async best-practices violations in this method.
            //
            // Anti-pattern #1: Ignore request cancellation by creating a brand new token.
            // Anti-pattern #2: Sync-over-async via .Result (thread-blocking in a request path).
            //
            // Fix guidelines:
            // - Use the incoming cancellationToken (ASP.NET binds it to RequestAborted).
            // - Await async calls; do not block.
            

            // TODO Week 22: Remove this redundant call and sync-over-async.
            // This duplicates work and blocks a thread waiting for async I/O.
            // TODO Week 22: Avoid Task.Run for normal request logic AND avoid .Result.
            // This work is CPU-bound and fast; just compute it synchronously.
        }

        // TODO Week 22: Remove Task.Run usage. Prefer synchronous code for synchronous work.
        // If this represented real async I/O, it should be awaited by the caller (no .Result).
        private Task<int> CountCompletedTasksAsync(List<TaskDto> tasks, CancellationToken cancellationToken)
        {
            return Task.Run(() => tasks.Count(t => t.IsCompleted), cancellationToken);
        }

        private async Task SimulateAuditLogWriteAsync(int projectId, CancellationToken cancellationToken)
        {
            await Task.Delay(25, cancellationToken);
            _ = projectId; // Placeholder so the parameter isn't "unused" if refactors move code around.
        }
    }
}
using System;

namespace TaskFlowAPI.DTOs.Responses
/// <summary>
/// Represents a lightweight, summarized view of a project.
/// This is useful for API endpoints that need to display a list of projects
/// without the overhead of including all associated tasks.
/// A lightweight summary of a project. To be implemented in Week 13.
/// </summary>
{
    public class ProjectSummaryDto
    {
        /// <summary>
    /// The unique identifier for the project.
    /// </summary>
        public int Id { get; set; }
        
        /// <summary>
    /// The name of the project.
    /// Initialized to `string.Empty` to avoid null reference issues.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// The total number of tasks associated with this project.
    /// </summary>
        public int TotalTasks { get; set; }

    /// <summary>
    /// The number of tasks within this project that are marked as completed.
    /// </summary>
        public int CompletedTasks { get; set; }
        public decimal PercentageComplete { get; set; }
        public int OverdueTasks { get; set; }
        public int HighPriorityTasks { get; set; }
        public DateTime? NextUpcomingDeadline { get; set; }
    }
}

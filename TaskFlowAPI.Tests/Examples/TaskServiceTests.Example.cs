using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using TaskFlowAPI.DTOs.Requests;
using TaskFlowAPI.Entities;
using TaskFlowAPI.Repositories.Interfaces;
using TaskFlowAPI.Services.Tasks;

namespace TaskFlowAPI.Tests.Examples;

public class TaskServiceTestsExample
{
    [Fact(Skip = "Example only - Week 7 students will create their own passing tests.")]
    public async Task CreateTask_AddsTask_WhenRequestIsValid()
    {
        // ARRANGE (Example only)
        var repositoryMock = new Mock<ITaskRepository>();
        var loggerMock = new Mock<ILogger<TaskService>>();

        var request = new CreateTaskRequest
        {
            Title = "Document scaffolding",
            Description = "Demonstration of Arrange/Act/Assert",
            Priority = 2,
            ProjectId = 1
        };

        repositoryMock
            .Setup(repo => repo.CreateAsync(It.IsAny<TaskEntity>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((TaskEntity entity, CancellationToken _) =>
            {
                entity.Id = 42;
                return entity;
            });

        var service = new TaskService(repositoryMock.Object, loggerMock.Object);

        // ACT (Week 7 students will remove exception by implementing Add)
        var result = await service.Add(request);

        // ASSERT
        result.Title.Should().Be("Document scaffolding");
        result.Priority.Should().Be(2);
        repositoryMock.Verify(repo => repo.CreateAsync(It.IsAny<TaskEntity>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}

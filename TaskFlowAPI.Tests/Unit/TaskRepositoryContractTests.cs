using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using TaskFlowAPI.Data;
using TaskFlowAPI.Entities;
using TaskFlowAPI.Repositories;
using TaskFlowAPI.Repositories.Interfaces;
using Xunit;

namespace TaskFlowAPI.Tests.Unit;

/// <summary>
/// Week 13 scaffolding: Repository contract tests (LSP).
///
/// Contract tests prove that different implementations of the same interface behave the same way.
/// If code works with the real repository, it must also work with the fake repository (and vice versa).
///
/// TODO Week 13:
/// - Remove the Skip attribute(s).
/// - Implement <see cref="FakeTaskRepository"/> to satisfy these contracts.
/// - If tests fail for the real repository, decide whether the contract is wrong or the implementation is wrong.
/// </summary>
public class TaskRepositoryContractTests
{
    // NOTE: These tests are skipped in the curriculum repo because earlier weeks intentionally
    // leave some implementations incomplete. Week 13 students will un-skip and make them pass.

    [Theory(Skip = "Week 13 assignment: un-skip and make both repos honor the contract tests.")]
    [InlineData(RepositoryKind.Real)]
    [InlineData(RepositoryKind.Fake)]
    public async Task GetByIdAsync_WhenNotFound_ReturnsNull(RepositoryKind repositoryKind)
    {
        // Arrange
        await using var fixture = await RepositoryFixture.CreateAsync(repositoryKind);
        var repository = fixture.Repository;

        // Act
        var result = await repository.GetByIdAsync(id: 999, cancellationToken: default);

        // Assert (contract): return null; do not throw.
        result.Should().BeNull();
    }

    [Theory(Skip = "Week 13 assignment: un-skip and make both repos honor the contract tests.")]
    [InlineData(RepositoryKind.Real)]
    [InlineData(RepositoryKind.Fake)]
    public async Task CreateAsync_ReturnsEntityWithGeneratedId(RepositoryKind repositoryKind)
    {
        // Arrange
        await using var fixture = await RepositoryFixture.CreateAsync(repositoryKind);
        var repository = fixture.Repository;

        var entity = new TaskEntity
        {
            Title = "Week 13 contract test task",
            ProjectId = RepositoryFixture.DefaultProjectId
        };

        // Act
        var created = await repository.CreateAsync(entity, cancellationToken: default);

        // Assert (contract): created entity has an ID and is not null.
        created.Should().NotBeNull();
        created.Id.Should().BeGreaterThan(0);
    }

    [Theory(Skip = "Week 13 assignment: un-skip and make both repos honor the contract tests.")]
    [InlineData(RepositoryKind.Real)]
    [InlineData(RepositoryKind.Fake)]
    public async Task DeleteAsync_WhenEntityMissing_DoesNotThrow(RepositoryKind repositoryKind)
    {
        // Arrange
        await using var fixture = await RepositoryFixture.CreateAsync(repositoryKind);
        var repository = fixture.Repository;

        // This entity is intentionally not persisted first.
        var entity = new TaskEntity
        {
            Id = 999,
            Title = "Not persisted",
            ProjectId = RepositoryFixture.DefaultProjectId
        };

        // Act
        Func<Task> act = async () => await repository.DeleteAsync(entity, cancellationToken: default);

        // Assert (contract): idempotent delete (no throw).
        await act.Should().NotThrowAsync();
    }

    public enum RepositoryKind
    {
        Real,
        Fake
    }

    private sealed class RepositoryFixture : IAsyncDisposable
    {
        public const int DefaultProjectId = 1;

        private readonly TaskFlowDbContext? _dbContext;
        private readonly DbConnectionHandle? _connectionHandle;

        private RepositoryFixture(ITaskRepository repository, TaskFlowDbContext? dbContext, DbConnectionHandle? connectionHandle)
        {
            Repository = repository;
            _dbContext = dbContext;
            _connectionHandle = connectionHandle;
        }

        public ITaskRepository Repository { get; }

        public static async Task<RepositoryFixture> CreateAsync(RepositoryKind kind)
        {
            switch (kind)
            {
                case RepositoryKind.Fake:
                    return new RepositoryFixture(new FakeTaskRepository(), dbContext: null, connectionHandle: null);

                case RepositoryKind.Real:
                    var connectionHandle = await DbConnectionHandle.CreateSqliteInMemoryAsync();
                    var options = new DbContextOptionsBuilder<TaskFlowDbContext>()
                        .UseSqlite(connectionHandle.Connection)
                        .Options;

                    var dbContext = new TaskFlowDbContext(options);
                    await dbContext.Database.EnsureCreatedAsync();

                    // Ensure FK target exists for CreateAsync tests.
                    if (!await dbContext.Projects.AnyAsync(p => p.Id == DefaultProjectId))
                    {
                        dbContext.Projects.Add(new ProjectEntity { Id = DefaultProjectId, Name = "Week 13 Test Project" });
                        await dbContext.SaveChangesAsync();
                    }

                    return new RepositoryFixture(new TaskRepository(dbContext), dbContext, connectionHandle);

                default:
                    throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown repository kind");
            }
        }

        public async ValueTask DisposeAsync()
        {
            if (_dbContext != null)
            {
                await _dbContext.DisposeAsync();
            }

            if (_connectionHandle != null)
            {
                await _connectionHandle.DisposeAsync();
            }
        }
    }

    private sealed class DbConnectionHandle : IAsyncDisposable
    {
        private DbConnectionHandle(Microsoft.Data.Sqlite.SqliteConnection connection)
        {
            Connection = connection;
        }

        public Microsoft.Data.Sqlite.SqliteConnection Connection { get; }

        public static async Task<DbConnectionHandle> CreateSqliteInMemoryAsync()
        {
            // Uses SQLite in-memory mode; keeping the connection open keeps the DB alive.
            // This relies on packages already in the solution (no new NuGet packages).
            var connection = new Microsoft.Data.Sqlite.SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();
            return new DbConnectionHandle(connection);
        }

        public async ValueTask DisposeAsync()
        {
            await Connection.DisposeAsync();
        }
    }
}

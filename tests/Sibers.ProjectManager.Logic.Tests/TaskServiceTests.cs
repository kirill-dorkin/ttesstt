using Sibers.ProjectManager.Data.Entities;
using Sibers.ProjectManager.Logic.Tasks;

namespace Sibers.ProjectManager.Logic.Tests;

public sealed class TaskServiceTests
{
    [Fact]
    public async Task CreateAsync_Fails_WhenProjectDoesNotExist()
    {
        var (connection, db) = await DbTestUtils.CreateSqliteInMemoryDbAsync();
        await using (connection)
        await using (db)
        {
            var service = new ProjectTaskService(db);

            var result = await service.CreateAsync(new ProjectTaskCreateModel(
                ProjectId: 123,
                Name: "Test Task",
                AuthorEmployeeId: 1,
                ExecutorEmployeeId: null,
                Status: ProjectTaskStatus.ToDo,
                Comment: null,
                Priority: 1
            ), CancellationToken.None);

            Assert.False(result.IsSuccess);
        }
    }
}


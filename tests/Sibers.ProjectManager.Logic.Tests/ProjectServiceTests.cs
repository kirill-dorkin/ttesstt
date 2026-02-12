using Sibers.ProjectManager.Logic.Projects;

namespace Sibers.ProjectManager.Logic.Tests;

public sealed class ProjectServiceTests
{
    [Fact]
    public async Task CreateAsync_Fails_WhenEndDateIsBeforeStartDate()
    {
        var (connection, db) = await DbTestUtils.CreateSqliteInMemoryDbAsync();
        await using (connection)
        await using (db)
        {
            var service = new ProjectService(db);

            var result = await service.CreateAsync(new ProjectCreateModel(
                "Test Project",
                new DateTime(2026, 1, 2),
                new DateTime(2026, 1, 1),
                1
            ), CancellationToken.None);

            Assert.False(result.IsSuccess);
        }
    }
}


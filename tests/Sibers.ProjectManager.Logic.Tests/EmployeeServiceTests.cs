using Sibers.ProjectManager.Logic.Employees;

namespace Sibers.ProjectManager.Logic.Tests;

public sealed class EmployeeServiceTests
{
    [Fact]
    public async Task CreateAsync_Fails_WhenEmailIsNotUnique()
    {
        var (connection, db) = await DbTestUtils.CreateSqliteInMemoryDbAsync();
        await using (connection)
        await using (db)
        {
            var service = new EmployeeService(db);

            var first = await service.CreateAsync(
                new EmployeeCreateModel("Ivan", "Petrov", null, "IVAN.PETROV@EXAMPLE.COM"),
                CancellationToken.None);

            Assert.True(first.IsSuccess);

            var second = await service.CreateAsync(
                new EmployeeCreateModel("Ivan", "Petrov", null, "ivan.petrov@example.com"),
                CancellationToken.None);

            Assert.False(second.IsSuccess);
        }
    }
}


using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Infrastructure.Data;
using EmployeeManagement.Infrastructure.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Tests.IntegrationTests
{
    public class EmployeeRepositoryTests : IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly EmployeeRepository _repository;

        public EmployeeRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);
            _repository = new EmployeeRepository(_context);
        }

        [Fact]
        public async Task AddAsync_ValidEmployee_EmployeeIsAdded()
        {
            // Arrange
            var employee = new Employee("Test Employee", DateTime.Now, "Tester", 45000, "QA");

            // Act
            var result = await _repository.AddAsync(employee);

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().NotBeEmpty();
            (await _context.Employees.CountAsync()).Should().Be(1);
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}

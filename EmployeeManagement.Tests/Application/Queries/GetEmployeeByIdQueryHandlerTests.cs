using EmployeeManagement.Application.Handlers;
using EmployeeManagement.Application.Queries;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace EmployeeManagement.Tests.Application.Queries
{
    public class GetEmployeeByIdQueryHandlerTests
    {
        private readonly Mock<IEmployeeRepository> _mockRepository;
        private readonly GetEmployeeByIdQueryHandler _handler;

        public GetEmployeeByIdQueryHandlerTests()
        {
            _mockRepository = new Mock<IEmployeeRepository>();
            _handler = new GetEmployeeByIdQueryHandler(_mockRepository.Object);
        }

        [Fact]
        public async Task Handle_ExistingEmployee_ReturnsEmployeeDto()
        {
            // Arrange
            var employeeId = Guid.NewGuid();
            var employee = new Employee("John Doe", DateTime.Now, "Developer", 50000, "IT")
            {
                Id = employeeId
            };

            var query = new GetEmployeeByIdQuery(employeeId);

            _mockRepository.Setup(x => x.GetByIdAsync(employeeId))
                .ReturnsAsync(employee);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(employeeId);
            result.FullName.Should().Be("John Doe");
            result.Position.Should().Be("Developer");
            result.Salary.Should().Be(50000);
            result.Department.Should().Be("IT");
        }

        [Fact]
        public async Task Handle_NonExistingEmployee_ReturnsNull()
        {
            // Arrange
            var employeeId = Guid.NewGuid();
            var query = new GetEmployeeByIdQuery(employeeId);

            _mockRepository.Setup(x => x.GetByIdAsync(employeeId))
                .ReturnsAsync((Employee?)null);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().BeNull();
        }
    }
}

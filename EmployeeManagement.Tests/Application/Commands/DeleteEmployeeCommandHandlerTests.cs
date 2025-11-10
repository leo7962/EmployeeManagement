using EmployeeManagement.Application.Commands;
using EmployeeManagement.Application.Handlers;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Exceptions;
using EmployeeManagement.Domain.Interfaces;
using FluentAssertions;
using MediatR;
using Moq;

namespace EmployeeManagement.Tests.Application.Commands
{
    public class DeleteEmployeeCommandHandlerTests
    {
        private readonly Mock<IEmployeeRepository> _mockRepository;
        private readonly DeleteEmployeeCommandHandler _handler;

        public DeleteEmployeeCommandHandlerTests()
        {
            _mockRepository = new Mock<IEmployeeRepository>();
            _handler = new DeleteEmployeeCommandHandler(_mockRepository.Object);
        }

        [Fact]
        public async Task Handle_ExistingEmployee_DeletesEmployee()
        {
            // Arrange
            var employeeId = Guid.NewGuid();
            var employee = new Employee("John Doe", DateTime.Now, "Developer", 50000, "IT")
            {
                Id = employeeId
            };

            var command = new DeleteEmployeeCommand(employeeId);

            _mockRepository.Setup(x => x.GetByIdAsync(employeeId))
                .ReturnsAsync(employee);

            _mockRepository.Setup(x => x.ExistsAsync(employeeId))
                .ReturnsAsync(true);

            _mockRepository.Setup(x => x.DeleteAsync(employeeId))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            _mockRepository.Verify(x => x.DeleteAsync(employeeId), Times.Once);
            result.Should().Be(Unit.Value);
        }

        [Fact]
        public async Task Handle_NonExistingEmployee_ThrowsException()
        {
            // Arrange
            var employeeId = Guid.NewGuid();
            var command = new DeleteEmployeeCommand(employeeId);

            _mockRepository.Setup(x => x.GetByIdAsync(employeeId))
                .ReturnsAsync((Employee?)null);

            // Act & Assert
            await Assert.ThrowsAsync<EmployeeNotFoundException>(() =>
                _handler.Handle(command, CancellationToken.None));
        }
    }
}

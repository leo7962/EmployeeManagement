using EmployeeManagement.Application.Commands;
using EmployeeManagement.Application.Handlers;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Exceptions;
using EmployeeManagement.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace EmployeeManagement.Tests.Application.Commands
{
    public class CreateEmployeeCommandHandlerTests
    {
        private readonly Mock<IEmployeeRepository> _mockRepository;
        private readonly CreateEmployeeCommandHandler _handler;

        public CreateEmployeeCommandHandlerTests()
        {
            _mockRepository = new Mock<IEmployeeRepository>();
            _handler = new CreateEmployeeCommandHandler(_mockRepository.Object);
        }

        [Fact]
        public async Task Handle_ValidCommand_ReturnsEmployeeId()
        {
            // Arrange
            var command = new CreateEmployeeCommand(
                "John Doe",
                DateTime.Now,
                "Developer",
                50000,
                "IT"
            );

            _mockRepository.Setup(x => x.AddAsync(It.IsAny<Employee>()))
                .ReturnsAsync((Employee emp) => emp);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().NotBeEmpty();
            _mockRepository.Verify(x => x.AddAsync(It.IsAny<Employee>()), Times.Once);
        }

        [Fact]
        public async Task Handle_InvalidSalary_ThrowsException()
        {
            // Arrange
            var command = new CreateEmployeeCommand(
                "John Doe",
                DateTime.Now,
                "Developer",
                -1000,  // Invalid salary
                "IT"
            );

            // Act & Assert
            await Assert.ThrowsAsync<InvalidEmployeeDataException>(() =>
                _handler.Handle(command, CancellationToken.None));
        }
    }
}

using EmployeeManagement.API.Controllers;
using EmployeeManagement.Application.Commands;
using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Application.Queries;
using EmployeeManagement.Domain.Exceptions;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;

namespace EmployeeManagement.Tests.API.Controllers
{
    public class EmployeesControllerTests
    {
        private readonly Mock<IMediator> _mockMediator;
        private readonly Mock<ILogger<EmployeesController>> _mockLogger;
        private readonly EmployeesController _controller;

        public EmployeesControllerTests()
        {
            _mockMediator = new Mock<IMediator>();
            _mockLogger = new Mock<ILogger<EmployeesController>>();
            _controller = new EmployeesController(_mockMediator.Object, _mockLogger.Object);
        }

        [Fact]
        public async Task GetEmployees_WithSearchTerm_ReturnsFilteredEmployees()
        {
            // Arrange
            var expectedEmployees = new List<EmployeeDto>
            {
                new() { Id = Guid.NewGuid(), FullName = "John Doe", Position = "Developer", Salary = 50000, Department = "IT" }
            };

            _mockMediator.Setup(m => m.Send(It.IsAny<GetEmployeesQuery>(), It.IsAny<CancellationToken>()))
                       .ReturnsAsync(expectedEmployees);

            // Act
            var result = await _controller.GetEmployees("John");

            // Assert
            var okResult = result.Result as OkObjectResult;
            okResult.Value.Should().BeEquivalentTo(expectedEmployees);
            _mockMediator.Verify(m => m.Send(It.Is<GetEmployeesQuery>(q => q.SearchTerm == "John"), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetEmployees_WithoutSearchTerm_ReturnsAllEmployees()
        {
            // Arrange
            var expectedEmployees = new List<EmployeeDto>
            {
                new() { Id = Guid.NewGuid(), FullName = "John Doe", Position = "Developer", Salary = 50000, Department = "IT" },
                new() { Id = Guid.NewGuid(), FullName = "Jane Smith", Position = "Manager", Salary = 60000, Department = "HR" }
            };

            _mockMediator.Setup(m => m.Send(It.IsAny<GetEmployeesQuery>(), It.IsAny<CancellationToken>()))
                       .ReturnsAsync(expectedEmployees);

            // Act
            var result = await _controller.GetEmployees(null);

            // Assert
            var okResult = result.Result as OkObjectResult;
            okResult.Value.Should().BeEquivalentTo(expectedEmployees);
            _mockMediator.Verify(m => m.Send(It.Is<GetEmployeesQuery>(q => q.SearchTerm == null), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetEmployees_WhenExceptionOccurs_ReturnsInternalServerError()
        {
            // Arrange
            _mockMediator.Setup(m => m.Send(It.IsAny<GetEmployeesQuery>(), It.IsAny<CancellationToken>()))
                       .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.GetEmployees("John");

            // Assert
            var statusCodeResult = result.Result as ObjectResult;
            statusCodeResult.StatusCode.Should().Be(500);
            statusCodeResult.Value.Should().Be("An error occurred while retrieving employees.");
        }

        [Fact]
        public async Task GetEmployee_ExistingId_ReturnsEmployee()
        {
            // Arrange
            var employeeId = Guid.NewGuid();
            var expectedEmployee = new EmployeeDto
            {
                Id = employeeId,
                FullName = "John Doe",
                Position = "Developer",
                Salary = 50000,
                Department = "IT"
            };

            _mockMediator.Setup(m => m.Send(It.IsAny<GetEmployeeByIdQuery>(), It.IsAny<CancellationToken>()))
                       .ReturnsAsync(expectedEmployee);

            // Act
            var result = await _controller.GetEmployee(employeeId);

            // Assert
            var okResult = result.Result as OkObjectResult;
            okResult.Value.Should().BeEquivalentTo(expectedEmployee);
            _mockMediator.Verify(m => m.Send(It.Is<GetEmployeeByIdQuery>(q => q.Id == employeeId), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetEmployee_NonExistingId_ReturnsNotFound()
        {
            // Arrange
            var employeeId = Guid.NewGuid();

            _mockMediator.Setup(m => m.Send(It.IsAny<GetEmployeeByIdQuery>(), It.IsAny<CancellationToken>()))
                       .ReturnsAsync((EmployeeDto?)null);

            // Act
            var result = await _controller.GetEmployee(employeeId);

            // Assert
            var notFoundResult = result.Result as NotFoundObjectResult;
            notFoundResult.StatusCode.Should().Be(404);
            notFoundResult.Value.Should().Be($"Employee with ID {employeeId} was not found.");
        }

        [Fact]
        public async Task GetEmployee_WhenExceptionOccurs_ReturnsInternalServerError()
        {
            // Arrange
            var employeeId = Guid.NewGuid();
            _mockMediator.Setup(m => m.Send(It.IsAny<GetEmployeeByIdQuery>(), It.IsAny<CancellationToken>()))
                       .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.GetEmployee(employeeId);

            // Assert
            var statusCodeResult = result.Result as ObjectResult;
            statusCodeResult.StatusCode.Should().Be(500);
            statusCodeResult.Value.Should().Be("An error occurred while processing your request.");
        }

        [Fact]
        public async Task CreateEmployee_ValidData_ReturnsEmployeeId()
        {
            // Arrange
            var createDto = new CreateEmployeeDto
            {
                FullName = "John Doe",
                HireDate = DateTime.Now,
                Position = "Developer",
                Salary = 50000,
                Department = "IT"
            };

            var expectedId = Guid.NewGuid();
            _mockMediator.Setup(m => m.Send(It.IsAny<CreateEmployeeCommand>(), It.IsAny<CancellationToken>()))
                       .ReturnsAsync(expectedId);

            // Act
            var result = await _controller.CreateEmployee(createDto);

            // Assert
            var okResult = result.Result as OkObjectResult;
            okResult.Value.Should().Be(expectedId);
            _mockMediator.Verify(m => m.Send(It.Is<CreateEmployeeCommand>(
                c => c.FullName == createDto.FullName &&
                     c.Salary == createDto.Salary &&
                     c.Department == createDto.Department),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task CreateEmployee_EmptyFullName_ReturnsBadRequest()
        {
            // Arrange
            var createDto = new CreateEmployeeDto
            {
                FullName = "",
                HireDate = DateTime.Now,
                Position = "Developer",
                Salary = 50000,
                Department = "IT"
            };

            // Act
            var result = await _controller.CreateEmployee(createDto);

            // Assert
            var badRequestResult = result.Result as BadRequestObjectResult;
            badRequestResult.StatusCode.Should().Be(400);
            badRequestResult.Value.Should().Be("Full name is required.");
            _mockMediator.Verify(m => m.Send(It.IsAny<CreateEmployeeCommand>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task CreateEmployee_InvalidSalary_ReturnsBadRequest()
        {
            // Arrange
            var createDto = new CreateEmployeeDto
            {
                FullName = "John Doe",
                HireDate = DateTime.Now,
                Position = "Developer",
                Salary = -1000,
                Department = "IT"
            };

            // Act
            var result = await _controller.CreateEmployee(createDto);

            // Assert
            var badRequestResult = result.Result as BadRequestObjectResult;
            badRequestResult.StatusCode.Should().Be(400);
            badRequestResult.Value.Should().Be("Salary must be greater than zero.");
            _mockMediator.Verify(m => m.Send(It.IsAny<CreateEmployeeCommand>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task CreateEmployee_WhenInvalidDataException_ReturnsBadRequest()
        {
            // Arrange
            var createDto = new CreateEmployeeDto
            {
                FullName = "John Doe",
                HireDate = DateTime.Now,
                Position = "Developer",
                Salary = 50000,
                Department = "IT"
            };

            _mockMediator.Setup(m => m.Send(It.IsAny<CreateEmployeeCommand>(), It.IsAny<CancellationToken>()))
                       .ThrowsAsync(new InvalidEmployeeDataException("Invalid department"));

            // Act
            var result = await _controller.CreateEmployee(createDto);

            // Assert
            var badRequestResult = result.Result as BadRequestObjectResult;
            badRequestResult.StatusCode.Should().Be(400);
            badRequestResult.Value.Should().Be("Invalid employee data: Invalid department");
        }

        [Fact]
        public async Task CreateEmployee_WhenExceptionOccurs_ReturnsInternalServerError()
        {
            // Arrange
            var createDto = new CreateEmployeeDto
            {
                FullName = "John Doe",
                HireDate = DateTime.Now,
                Position = "Developer",
                Salary = 50000,
                Department = "IT"
            };

            _mockMediator.Setup(m => m.Send(It.IsAny<CreateEmployeeCommand>(), It.IsAny<CancellationToken>()))
                       .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.CreateEmployee(createDto);

            // Assert
            var statusCodeResult = result.Result as ObjectResult;
            statusCodeResult.StatusCode.Should().Be(500);
            statusCodeResult.Value.Should().Be("An error occurred while creating the employee.");
        }

        [Fact]
        public async Task UpdateEmployee_ValidData_ReturnsNoContent()
        {
            // Arrange
            var employeeId = Guid.NewGuid();
            var updateDto = new UpdateEmployeeDto
            {
                FullName = "John Doe Updated",
                Position = "Senior Developer",
                Salary = 60000,
                Department = "IT"
            };

            _mockMediator.Setup(m => m.Send(It.IsAny<UpdateEmployeeCommand>(), It.IsAny<CancellationToken>()))
                       .ReturnsAsync(Unit.Value);

            // Act
            var result = await _controller.UpdateEmployee(employeeId, updateDto);

            // Assert
            result.Should().BeOfType<NoContentResult>();
            _mockMediator.Verify(m => m.Send(It.Is<UpdateEmployeeCommand>(
                c => c.Id == employeeId &&
                     c.FullName == updateDto.FullName &&
                     c.Salary == updateDto.Salary),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task UpdateEmployee_NonExistingId_ReturnsNotFound()
        {
            // Arrange
            var employeeId = Guid.NewGuid();
            var updateDto = new UpdateEmployeeDto
            {
                FullName = "John Doe Updated",
                Position = "Senior Developer",
                Salary = 60000,
                Department = "IT"
            };

            _mockMediator.Setup(m => m.Send(It.IsAny<UpdateEmployeeCommand>(), It.IsAny<CancellationToken>()))
                       .ThrowsAsync(new EmployeeNotFoundException(employeeId));

            // Act
            var result = await _controller.UpdateEmployee(employeeId, updateDto);

            // Assert
            var notFoundResult = result as NotFoundObjectResult;
            notFoundResult.StatusCode.Should().Be(404);
            notFoundResult.Value.Should().Be($"Employee with ID {employeeId} was not found.");
        }

        [Fact]
        public async Task UpdateEmployee_InvalidData_ReturnsBadRequest()
        {
            // Arrange
            var employeeId = Guid.NewGuid();
            var updateDto = new UpdateEmployeeDto
            {
                FullName = "",
                Position = "Senior Developer",
                Salary = 60000,
                Department = "IT"
            };

            // Act
            var result = await _controller.UpdateEmployee(employeeId, updateDto);

            // Assert
            var badRequestResult = result as BadRequestObjectResult;
            badRequestResult.StatusCode.Should().Be(400);
            badRequestResult.Value.Should().Be("Full name is required.");
            _mockMediator.Verify(m => m.Send(It.IsAny<UpdateEmployeeCommand>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task DeleteEmployee_ExistingId_ReturnsNoContent()
        {
            // Arrange
            var employeeId = Guid.NewGuid();

            _mockMediator.Setup(m => m.Send(It.IsAny<DeleteEmployeeCommand>(), It.IsAny<CancellationToken>()))
                       .ReturnsAsync(Unit.Value);

            // Act
            var result = await _controller.DeleteEmployee(employeeId);

            // Assert
            result.Should().BeOfType<NoContentResult>();
            _mockMediator.Verify(m => m.Send(It.Is<DeleteEmployeeCommand>(c => c.Id == employeeId), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task DeleteEmployee_NonExistingId_ReturnsNotFound()
        {
            // Arrange
            var employeeId = Guid.NewGuid();

            _mockMediator.Setup(m => m.Send(It.IsAny<DeleteEmployeeCommand>(), It.IsAny<CancellationToken>()))
                       .ThrowsAsync(new EmployeeNotFoundException(employeeId));

            // Act
            var result = await _controller.DeleteEmployee(employeeId);

            // Assert
            var notFoundResult = result as NotFoundObjectResult;
            notFoundResult.StatusCode.Should().Be(404);
            notFoundResult.Value.Should().Be($"Employee with ID {employeeId} was not found.");
        }

        [Fact]
        public async Task DeleteEmployee_WhenExceptionOccurs_ReturnsInternalServerError()
        {
            // Arrange
            var employeeId = Guid.NewGuid();

            _mockMediator.Setup(m => m.Send(It.IsAny<DeleteEmployeeCommand>(), It.IsAny<CancellationToken>()))
                       .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.DeleteEmployee(employeeId);

            // Assert
            var statusCodeResult = result as ObjectResult;
            statusCodeResult.StatusCode.Should().Be(500);
            statusCodeResult.Value.Should().Be("An error occurred while deleting the employee.");
        }
    }
}

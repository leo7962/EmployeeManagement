using EmployeeManagement.Application.Commands;
using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Application.Queries;
using EmployeeManagement.Domain.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<EmployeesController> _logger;

        public EmployeesController(IMediator mediator, ILogger<EmployeesController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetEmployees([FromQuery] string? search = null)
        {
            try
            {
                _logger.LogInformation("Getting employees with search term: {SearchTerm}", search ?? "null");

                var query = new GetEmployeesQuery(search);
                var result = await _mediator.Send(query);

                _logger.LogInformation("Retrieved {Count} employees", result.Count());
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting employees with search term: {SearchTerm}", search);
                return StatusCode(500, "An error occurred while retrieving employees.");
            }
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<EmployeeDto>> GetEmployee(Guid id)
        {
            try
            {
                _logger.LogInformation("Getting employee with ID: {EmployeeId}", id);

                var query = new GetEmployeeByIdQuery(id);
                var result = await _mediator.Send(query);

                if (result == null)
                {
                    _logger.LogWarning("Employee with ID {EmployeeId} was not found", id);
                    return NotFound($"Employee with ID {id} was not found.");
                }

                _logger.LogInformation("Successfully retrieved employee with ID: {EmployeeId}", id);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting employee with ID: {EmployeeId}", id);
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        [HttpPost]
        public async Task<ActionResult<Guid>> CreateEmployee(CreateEmployeeDto createDto)
        {
            try
            {
                _logger.LogInformation("Creating new employee: {EmployeeName}", createDto.FullName);

                // Validación básica del DTO
                if (string.IsNullOrWhiteSpace(createDto.FullName))
                    return BadRequest("Full name is required.");

                if (createDto.Salary <= 0)
                    return BadRequest("Salary must be greater than zero.");

                var command = new CreateEmployeeCommand(
                    createDto.FullName,
                    createDto.HireDate,
                    createDto.Position,
                    createDto.Salary,
                    createDto.Department
                );

                var result = await _mediator.Send(command);

                _logger.LogInformation("Successfully created employee with ID: {EmployeeId}", result);
                return Ok(result);
            }
            catch (InvalidEmployeeDataException ex)
            {
                _logger.LogWarning("Invalid employee data: {ErrorMessage}", ex.Message);
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating employee: {EmployeeName}", createDto.FullName);
                return StatusCode(500, "An error occurred while creating the employee.");
            }
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateEmployee(Guid id, UpdateEmployeeDto updateDto)
        {
            try
            {
                _logger.LogInformation("Updating employee with ID: {EmployeeId}", id);

                // Validación básica del DTO
                if (string.IsNullOrWhiteSpace(updateDto.FullName))
                    return BadRequest("Full name is required.");

                if (updateDto.Salary <= 0)
                    return BadRequest("Salary must be greater than zero.");

                var command = new UpdateEmployeeCommand(
                    id,
                    updateDto.FullName,
                    updateDto.Position,
                    updateDto.Salary,
                    updateDto.Department
                );

                await _mediator.Send(command);

                _logger.LogInformation("Successfully updated employee with ID: {EmployeeId}", id);
                return NoContent();
            }
            catch (EmployeeNotFoundException)
            {
                _logger.LogWarning("Employee with ID {EmployeeId} was not found for update", id);
                return NotFound($"Employee with ID {id} was not found.");
            }
            catch (InvalidEmployeeDataException ex)
            {
                _logger.LogWarning("Invalid employee data for update: {ErrorMessage}", ex.Message);
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating employee with ID: {EmployeeId}", id);
                return StatusCode(500, "An error occurred while updating the employee.");
            }
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteEmployee(Guid id)
        {
            try
            {
                _logger.LogInformation("Deleting employee with ID: {EmployeeId}", id);

                var command = new DeleteEmployeeCommand(id);
                await _mediator.Send(command);

                _logger.LogInformation("Successfully deleted employee with ID: {EmployeeId}", id);
                return NoContent();
            }
            catch (EmployeeNotFoundException)
            {
                _logger.LogWarning("Employee with ID {EmployeeId} was not found for deletion", id);
                return NotFound($"Employee with ID {id} was not found.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting employee with ID: {EmployeeId}", id);
                return StatusCode(500, "An error occurred while deleting the employee.");
            }
        }
    }
}

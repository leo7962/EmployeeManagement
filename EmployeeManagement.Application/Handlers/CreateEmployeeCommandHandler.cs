using EmployeeManagement.Application.Commands;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Exceptions;
using EmployeeManagement.Domain.Interfaces;
using MediatR;

namespace EmployeeManagement.Application.Handlers
{
    public class CreateEmployeeCommandHandler : IRequestHandler<CreateEmployeeCommand, Guid>
    {
        private readonly IEmployeeRepository _repository;

        public CreateEmployeeCommandHandler(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        public async Task<Guid> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
        {
            // Validaciones de negocio
            if (request.Salary <= 0)
                throw new InvalidEmployeeDataException("Salary must be greater than zero.");

            if (string.IsNullOrWhiteSpace(request.FullName))
                throw new InvalidEmployeeDataException("Full name is required.");

            var employee = new Employee(
                request.FullName,
                request.HireDate,
                request.Position,
                request.Salary,
                request.Department
            );

            await _repository.AddAsync(employee);
            return employee.Id;
        }
    }
}

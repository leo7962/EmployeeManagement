using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Application.Queries;
using EmployeeManagement.Domain.Interfaces;
using MediatR;

namespace EmployeeManagement.Application.Handlers
{
    public class GetEmployeeByIdQueryHandler : IRequestHandler<GetEmployeeByIdQuery, EmployeeDto?>
    {
        private readonly IEmployeeRepository _repository;

        public GetEmployeeByIdQueryHandler(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        public async Task<EmployeeDto?> Handle(GetEmployeeByIdQuery request, CancellationToken cancellationToken)
        {
            var employee = await _repository.GetByIdAsync(request.Id);

            if (employee == null)
                return null;

            return new EmployeeDto
            {
                Id = employee.Id,
                FullName = employee.FullName,
                HireDate = employee.HireDate,
                Position = employee.Position,
                Salary = employee.Salary,
                Department = employee.Department
            };
        }
    }
}

using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Application.Queries;
using EmployeeManagement.Domain.Interfaces;
using MediatR;

namespace EmployeeManagement.Application.Handlers
{
    public class GetEmployeesQueryHandler : IRequestHandler<GetEmployeesQuery, IEnumerable<EmployeeDto>>
    {
        private readonly IEmployeeRepository _repository;

        public GetEmployeesQueryHandler(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<EmployeeDto>> Handle(GetEmployeesQuery request, CancellationToken cancellationToken)
        {
            IEnumerable<Domain.Entities.Employee> employees;

            if (string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                employees = await _repository.GetAllAsync();
            }
            else
            {
                employees = await _repository.SearchAsync(request.SearchTerm);
            }

            return employees.Select(e => new EmployeeDto
            {
                Id = e.Id,
                FullName = e.FullName,
                HireDate = e.HireDate,
                Position = e.Position,
                Salary = e.Salary,
                Department = e.Department
            });
        }
    }
}

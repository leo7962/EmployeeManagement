using EmployeeManagement.Application.DTOs;
using MediatR;

namespace EmployeeManagement.Application.Queries
{
    public record GetEmployeesQuery(string? SearchTerm = null)
        : IRequest<IEnumerable<EmployeeDto>>;

    public record GetEmployeeByIdQuery(Guid Id)
        : IRequest<EmployeeDto?>;
}

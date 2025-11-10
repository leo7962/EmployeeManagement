using MediatR;

namespace EmployeeManagement.Application.Commands
{
    public record CreateEmployeeCommand(
        string FullName,
        DateTime HireDate,
        string Position,
        decimal Salary,
        string Department) : IRequest<Guid>;

    public record UpdateEmployeeCommand(
    Guid Id,
    string FullName,
    string Position,
    decimal Salary,
    string Department) : IRequest<Unit>;

    public record DeleteEmployeeCommand(Guid Id) : IRequest<Unit>;

}
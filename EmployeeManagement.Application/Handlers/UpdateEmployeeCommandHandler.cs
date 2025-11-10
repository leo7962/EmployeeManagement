using EmployeeManagement.Application.Commands;
using EmployeeManagement.Domain.Exceptions;
using EmployeeManagement.Domain.Interfaces;
using MediatR;

namespace EmployeeManagement.Application.Handlers
{
    public class UpdateEmployeeCommandHandler : IRequestHandler<UpdateEmployeeCommand, Unit>
    {
        private readonly IEmployeeRepository _repository;

        public UpdateEmployeeCommandHandler(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        public async Task<Unit> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
        {
            var employee = await _repository.GetByIdAsync(request.Id);
            if (employee == null)
                throw new EmployeeNotFoundException(request.Id);

            if (request.Salary <= 0)
                throw new InvalidEmployeeDataException("Salary must be greater than zero.");

            employee.Update(request.FullName, request.Position, request.Salary, request.Department);
            await _repository.UpdateAsync(employee);

            return Unit.Value;
        }
    }
}

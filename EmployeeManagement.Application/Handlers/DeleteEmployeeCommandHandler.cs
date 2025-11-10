using EmployeeManagement.Application.Commands;
using EmployeeManagement.Domain.Exceptions;
using EmployeeManagement.Domain.Interfaces;
using MediatR;

namespace EmployeeManagement.Application.Handlers
{
    public class DeleteEmployeeCommandHandler : IRequestHandler<DeleteEmployeeCommand, Unit>
    {
        private readonly IEmployeeRepository _repository;

        public DeleteEmployeeCommandHandler(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        public async Task<Unit> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
        {
            var employeeExists = await _repository.ExistsAsync(request.Id);
            if (!employeeExists)
                throw new EmployeeNotFoundException(request.Id);

            await _repository.DeleteAsync(request.Id);
            return Unit.Value;
        }
    }
}

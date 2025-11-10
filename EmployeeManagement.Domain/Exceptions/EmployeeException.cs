namespace EmployeeManagement.Domain.Exceptions
{
    public abstract class EmployeeException : Exception
    {
        protected EmployeeException(string message) : base(message) { }
    }

    public class EmployeeNotFoundException : EmployeeException
    {
        public EmployeeNotFoundException(Guid id)
            : base($"Employee with ID {id} was not found.") { }
    }

    public class InvalidEmployeeDataException : EmployeeException
    {
        public InvalidEmployeeDataException(string message)
            : base($"Invalid employee data: {message}") { }
    }
}

namespace EmployeeManagement.Domain.Entities
{
    public class Employee
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public DateTime HireDate { get; set; }
        public string Position { get; set; } = string.Empty;
        public decimal Salary { get; set; }
        public string Department { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        private Employee() { }

        public Employee(string fullName, DateTime hireDate, string position, decimal salary, string department)
        {
            Id = Guid.NewGuid();
            FullName = fullName;
            HireDate = hireDate;
            Position = position;
            Salary = salary;
            Department = department;
            CreatedAt = DateTime.UtcNow;
        }

        public void Update(string fullName, string position, decimal salary, string department)
        {
            FullName = fullName;
            Position = position;
            Salary = salary;
            Department = department;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}

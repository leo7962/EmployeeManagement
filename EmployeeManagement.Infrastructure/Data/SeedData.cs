using EmployeeManagement.Domain.Entities;

namespace EmployeeManagement.Infrastructure.Data
{
    public static class SeedData
    {
        public static void Initialize(ApplicationDbContext context)
        {
            if (!context.Employees.Any())
            {
                var employees = new List<Employee>
                {
                    new Employee("Juan Pérez", new DateTime(2020, 1, 15), "Desarrollador Senior", 75000, "IT"),
                    new Employee("María García", new DateTime(2019, 3, 20), "Gerente de Proyectos", 85000, "IT"),
                    new Employee("Carlos López", new DateTime(2021, 6, 10), "Analista de RH", 55000, "HumanResources"),
                    new Employee("Ana Martínez", new DateTime(2018, 11, 5), "Contador Senior", 65000, "Finance"),
                    new Employee("Pedro Rodríguez", new DateTime(2022, 2, 28), "Especialista en Marketing", 50000, "Marketing")
                };

                context.Employees.AddRange(employees);
                context.SaveChanges();
            }
        }
    }
}

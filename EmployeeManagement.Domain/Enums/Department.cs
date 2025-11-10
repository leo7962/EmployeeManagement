namespace EmployeeManagement.Domain.Enums
{
    public enum Department
    {
        IT,
        HumanResources,
        Finance,
        Marketing,
        Sales,
        Operations,
        ResearchAndDevelopment
    }

    public static class DepartmentExtensions
    {
        public static string ToFriendlyString(this Department department)
        {
            return department switch
            {
                Department.IT => "Tecnología",
                Department.HumanResources => "Recursos Humanos",
                Department.Finance => "Finanzas",
                Department.Marketing => "Marketing",
                Department.Sales => "Ventas",
                Department.Operations => "Operaciones",
                Department.ResearchAndDevelopment => "Investigación y Desarrollo",
                _ => department.ToString()
            };
        }
    }
}

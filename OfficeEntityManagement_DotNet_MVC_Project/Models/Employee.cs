namespace OfficeEntityManagement_DotNet_MVC_Project.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime? DOB { get; set; }
        public string? Contact { get; set; }
        public string? Email { get; set; }

        public int? ManagerId { get; set; }
        public string? ManagerName { get; set; }

        public string? EmployeeRole { get; set; }

        public int? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }

        public int? DesignationId { get; set; }
        public string? DesignationName { get; set; }

        public string Status { get; set; } = "Active";
    }
}

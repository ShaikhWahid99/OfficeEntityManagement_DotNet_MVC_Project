namespace OfficeEntityManagement_DotNet_MVC_Project.Models
{
    public class Manager
    {
        public int ManagerId { get; set; }
        public string ManagerName { get; set; } = string.Empty;
    }

    public class Role
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string Status { get; set; } = "Active";
    }

    public class Department
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public string Status { get; set; } = "Active";
    }

    public class Designation
    {
        public int DesignationId { get; set; }
        public string DesignationName { get; set; } = string.Empty;
        public int? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public string Status { get; set; } = "Active";
    }
}

using Microsoft.Data.SqlClient;
using OfficeEntityManagement_DotNet_MVC_Project.Models;

namespace OfficeEntityManagement_DotNet_MVC_Project.Services
{
    public class EmployeeService
    {
        private readonly string _connectionString;

        public EmployeeService()
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            _connectionString = configuration.GetConnectionString("dbconn")
                ?? throw new InvalidOperationException("Connection string 'dbconn' not found in appsettings.json.");
        }

        public List<Employee> FetchEmployees()
        {
            List<Employee> employees = new List<Employee>();

            string query = @"
                SELECT
                    E.EmployeeId,
                    E.Name,
                    E.DOB,
                    E.Contact,
                    E.Email,
                    E.ManagerId,
                    M.ManagerName,
                    E.EmployeeRole,
                    E.DepartmentId,
                    D.DepartmentName,
                    E.DesignationId,
                    DS.DesignationName,
                    E.Status
                FROM Employees E
                LEFT JOIN Managers M ON E.ManagerId = M.ManagerId
                LEFT JOIN Departments D ON E.DepartmentId = D.DepartmentId
                LEFT JOIN Designations DS ON E.DesignationId = DS.DesignationId
                ORDER BY E.EmployeeId;";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Employee emp = new Employee
                            {
                                EmployeeId = Convert.ToInt32(reader["EmployeeId"]),
                                Name = reader["Name"].ToString() ?? string.Empty,
                                DOB = reader["DOB"] == DBNull.Value ? null : Convert.ToDateTime(reader["DOB"]),
                                Contact = reader["Contact"] == DBNull.Value ? null : reader["Contact"].ToString(),
                                Email = reader["Email"] == DBNull.Value ? null : reader["Email"].ToString(),
                                ManagerId = reader["ManagerId"] == DBNull.Value ? null : Convert.ToInt32(reader["ManagerId"]),
                                ManagerName = reader["ManagerName"] == DBNull.Value ? null : reader["ManagerName"].ToString(),
                                EmployeeRole = reader["EmployeeRole"] == DBNull.Value ? null : reader["EmployeeRole"].ToString(),
                                DepartmentId = reader["DepartmentId"] == DBNull.Value ? null : Convert.ToInt32(reader["DepartmentId"]),
                                DepartmentName = reader["DepartmentName"] == DBNull.Value ? null : reader["DepartmentName"].ToString(),
                                DesignationId = reader["DesignationId"] == DBNull.Value ? null : Convert.ToInt32(reader["DesignationId"]),
                                DesignationName = reader["DesignationName"] == DBNull.Value ? null : reader["DesignationName"].ToString(),
                                Status = reader["Status"] == DBNull.Value ? "Active" : reader["Status"].ToString() ?? "Active"
                            };

                            employees.Add(emp);
                        }
                    }
                }
            }

            return employees;
        }

        public List<Manager> FetchManagers()
        {
            List<Manager> managers = new List<Manager>();
            string query = "SELECT ManagerId, ManagerName FROM Managers ORDER BY ManagerName;";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            managers.Add(new Manager
                            {
                                ManagerId = Convert.ToInt32(reader["ManagerId"]),
                                ManagerName = reader["ManagerName"].ToString() ?? string.Empty
                            });
                        }
                    }
                }
            }

            return managers;
        }

        public List<Role> FetchRoles()
        {
            List<Role> roles = new List<Role>();
            string query = "SELECT RoleId, RoleName FROM Roles ORDER BY RoleId;";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            roles.Add(new Role
                            {
                                RoleId = Convert.ToInt32(reader["RoleId"]),
                                RoleName = reader["RoleName"].ToString() ?? string.Empty
                            });
                        }
                    }
                }
            }

            return roles;
        }

        public List<Department> FetchDepartments()
        {
            List<Department> departments = new List<Department>();
            string query = "SELECT DepartmentId, DepartmentName FROM Departments ORDER BY DepartmentName;";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            departments.Add(new Department
                            {
                                DepartmentId = Convert.ToInt32(reader["DepartmentId"]),
                                DepartmentName = reader["DepartmentName"].ToString() ?? string.Empty
                            });
                        }
                    }
                }
            }

            return departments;
        }

        public List<Designation> FetchDesignations()
        {
            List<Designation> designations = new List<Designation>();
            string query = "SELECT DesignationId, DesignationName FROM Designations ORDER BY DesignationName;";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            designations.Add(new Designation
                            {
                                DesignationId = Convert.ToInt32(reader["DesignationId"]),
                                DesignationName = reader["DesignationName"].ToString() ?? string.Empty
                            });
                        }
                    }
                }
            }

            return designations;
        }

        public bool AddEmployee(Employee emp)
        {
            string query = @"
                INSERT INTO Employees
                    (Name, DOB, Contact, Email, ManagerId, EmployeeRole, DepartmentId, DesignationId, Status)
                VALUES
                    (@Name, @DOB, @Contact, @Email, @ManagerId, @EmployeeRole, @DepartmentId, @DesignationId, @Status);";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", emp.Name);
                    cmd.Parameters.AddWithValue("@DOB", (object?)emp.DOB ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Contact", string.IsNullOrWhiteSpace(emp.Contact) ? DBNull.Value : emp.Contact);
                    cmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(emp.Email) ? DBNull.Value : emp.Email);
                    cmd.Parameters.AddWithValue("@ManagerId", (object?)emp.ManagerId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@EmployeeRole", string.IsNullOrWhiteSpace(emp.EmployeeRole) ? DBNull.Value : emp.EmployeeRole);
                    cmd.Parameters.AddWithValue("@DepartmentId", (object?)emp.DepartmentId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@DesignationId", (object?)emp.DesignationId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Status", string.IsNullOrWhiteSpace(emp.Status) ? "Active" : emp.Status);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }
    }
}

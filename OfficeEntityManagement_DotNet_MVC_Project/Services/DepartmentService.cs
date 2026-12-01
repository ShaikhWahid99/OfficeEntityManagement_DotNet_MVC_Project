using Microsoft.Data.SqlClient;
using OfficeEntityManagement_DotNet_MVC_Project.Models;

namespace OfficeEntityManagement_DotNet_MVC_Project.Services
{
    public class DepartmentService
    {
        private readonly string _connectionString;

        public DepartmentService()
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            _connectionString = configuration.GetConnectionString("dbconn")
                ?? throw new InvalidOperationException("Connection string 'dbconn' not found.");
        }

        public List<Department> FetchDepartments()
        {
            List<Department> departments = new List<Department>();
            string query = "SELECT DepartmentId, DepartmentName, Status FROM Departments ORDER BY DepartmentId;";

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
                                DepartmentName = reader["DepartmentName"].ToString() ?? string.Empty,
                                Status = reader["Status"] == DBNull.Value ? "Active" : reader["Status"].ToString() ?? "Active"
                            });
                        }
                    }
                }
            }

            return departments;
        }

        public bool AddDepartment(Department dept)
        {
            string query = "INSERT INTO Departments (DepartmentName, Status) VALUES (@DepartmentName, @Status);";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@DepartmentName", dept.DepartmentName);
                    cmd.Parameters.AddWithValue("@Status", string.IsNullOrWhiteSpace(dept.Status) ? "Active" : dept.Status);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }
    }
}

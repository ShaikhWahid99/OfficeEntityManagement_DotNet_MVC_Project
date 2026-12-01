using Microsoft.Data.SqlClient;
using OfficeEntityManagement_DotNet_MVC_Project.Models;

namespace OfficeEntityManagement_DotNet_MVC_Project.Services
{
    public class DesignationService
    {
        private readonly string _connectionString;

        public DesignationService()
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            _connectionString = configuration.GetConnectionString("dbconn")
                ?? throw new InvalidOperationException("Connection string 'dbconn' not found.");
        }

        public List<Designation> FetchDesignations()
        {
            List<Designation> designations = new List<Designation>();

            string query = @"
                SELECT
                    DS.DesignationId,
                    DS.DesignationName,
                    DS.DepartmentId,
                    D.DepartmentName,
                    DS.Status
                FROM Designations DS
                LEFT JOIN Departments D ON DS.DepartmentId = D.DepartmentId
                ORDER BY DS.DesignationId;";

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
                                DesignationName = reader["DesignationName"].ToString() ?? string.Empty,
                                DepartmentId = reader["DepartmentId"] == DBNull.Value ? null : Convert.ToInt32(reader["DepartmentId"]),
                                DepartmentName = reader["DepartmentName"] == DBNull.Value ? null : reader["DepartmentName"].ToString(),
                                Status = reader["Status"] == DBNull.Value ? "Active" : reader["Status"].ToString() ?? "Active"
                            });
                        }
                    }
                }
            }

            return designations;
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

        public bool AddDesignation(Designation desig)
        {
            string query = @"INSERT INTO Designations (DesignationName, DepartmentId, Status)
                             VALUES (@DesignationName, @DepartmentId, @Status);";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@DesignationName", desig.DesignationName);
                    cmd.Parameters.AddWithValue("@DepartmentId", (object?)desig.DepartmentId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Status", string.IsNullOrWhiteSpace(desig.Status) ? "Active" : desig.Status);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }
    }
}

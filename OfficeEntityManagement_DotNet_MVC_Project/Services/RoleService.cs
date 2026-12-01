using Microsoft.Data.SqlClient;
using OfficeEntityManagement_DotNet_MVC_Project.Models;

namespace OfficeEntityManagement_DotNet_MVC_Project.Services
{
    public class RoleService
    {
        private readonly string _connectionString;

        public RoleService()
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            _connectionString = configuration.GetConnectionString("dbconn")
                ?? throw new InvalidOperationException("Connection string 'dbconn' not found.");
        }

        public List<Role> FetchRoles()
        {
            List<Role> roles = new List<Role>();
            string query = "SELECT RoleId, RoleName, Status FROM Roles ORDER BY RoleId;";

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
                                RoleName = reader["RoleName"].ToString() ?? string.Empty,
                                Status = reader["Status"] == DBNull.Value ? "Active" : reader["Status"].ToString() ?? "Active"
                            });
                        }
                    }
                }
            }

            return roles;
        }

        public bool AddRole(Role role)
        {
            string query = "INSERT INTO Roles (RoleName, Status) VALUES (@RoleName, @Status);";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@RoleName", role.RoleName);
                    cmd.Parameters.AddWithValue("@Status", string.IsNullOrWhiteSpace(role.Status) ? "Active" : role.Status);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }
    }
}

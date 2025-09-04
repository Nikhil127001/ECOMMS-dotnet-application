using AspNetCoreGeneratedDocument;
using ECOOMS.Models;
using ECOOMS.Models.DTO;
using ECOOMS.Models.Locations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Diagnostics.Metrics;
using System.Linq.Expressions;

namespace ECOOMS.DATA
{
    public class UserRepository
    {
        private readonly string _connectionString;

        public UserRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public (string Username, string Role, string UserId)? ValidateUser(string username, string password)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT Username, Role, UserId FROM Users WHERE Username=@u AND Password=@p", conn);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return (reader["Username"].ToString(), reader["Role"].ToString(), reader["UserId"].ToString());
                    }
                }
            }
            return null;
        }


    }
}

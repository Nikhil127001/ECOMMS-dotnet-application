using ECOOMS.Models;
using Microsoft.Data.SqlClient;

namespace ECOOMS.DATA
{
    public class ProductRepository 
    {
        private readonly string _connectionString;
        public ProductRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");

        }


        public List<Products> GetProducts()
        { 
            var products = new List<Products>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                using (SqlCommand cmd  = new SqlCommand("_spGetAllProducts", conn))
                {
                    cmd.CommandType= System.Data.CommandType.StoredProcedure;
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            products.Add(new Products
                            {
                                ProductId = (int)reader["ProductId"],
                                Name  = (string)reader["Name"],
                                Price = (decimal)reader["Price"],
                                Description = (string)reader["Description"],
                                ImageUrl = (string)reader["ImageUrl"]
                            }
                            );
                        }
                    }
                }
            }
            return products;
        }


        public Products GetProductById(int? id)
        {
            Products product = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand("_spGetProductById", conn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    // ✅ Match the parameter name with the stored procedure
                    cmd.Parameters.AddWithValue("@id", id ?? (object)DBNull.Value);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            product = new Products
                            {
                                ProductId = (int)reader["ProductId"],
                                Name = reader["Name"].ToString(),
                                Price = (decimal)reader["Price"],
                                Description = reader["Description"].ToString(),
                                ImageUrl = reader["ImageUrl"].ToString()
                            };
                        }
                    }
                }
            }
            return product;
        }

    }
}

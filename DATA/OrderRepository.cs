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
    public class OrderRepository
    {
        private readonly string _connectionString;

        public OrderRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public List<Orders> GetOrders()
        {
            var orders = new List<Orders>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand("_spGetAllOrders", conn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var order = new Orders
                            {
                                OrderId = (int)reader["OrderId"],
                                ProductId = (int)reader["ProductId"],
                                UserId = reader["UserId"].ToString() ?? string.Empty,
                                Quantity = (int)reader["Quantity"],
                                TotalPrice = (decimal)reader["TotalPrice"],
                                Discount = (decimal)reader["Discount"],
                                Tax = (decimal)reader["Tax"],
                                GrandTotal = (decimal)reader["GrandTotal"],
                                ShippingAddress = reader["ShippingAddress"].ToString() ?? string.Empty,
                                CountryId = (int)reader["CountryId"],
                                StateId = (int)reader["StateId"],
                                CityId = (int)reader["CityId"],
                                OrderDate = (DateTime)reader["OrderDate"],
                                ApprovalStatus = reader["ApprovalStatus"].ToString() ?? string.Empty,
                                ApprovalDate = reader["ApprovalDate"] == DBNull.Value
    ? (DateTime?)null
    : (DateTime)reader["ApprovalDate"]
                            };

                            orders.Add(order);
                        }
                    }
                }
            }

            return orders;
        }

        public List<Country> GetCountries()
        {
            List<Country> Countries = new List<Country>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("_spGetCountries", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Countries.Add(new Country
                            {
                                CountryId = Convert.ToInt32(reader["CountryId"]),
                                CountryName = reader["CountryName"].ToString()
                            });
                        }
                    }

                }
            }
            return Countries;
        }

        public List<State> GetStates(int CountryId)
        {
            List<State> states = new List<State>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("_spGetCountryStatesCities", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CountryId", CountryId);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            states.Add(new State
                            {
                                StateId = Convert.ToInt32(reader["StateId"]),
                                StateName = reader["StateName"].ToString()
                            });
                        }
                    }

                }
            }
            return states;
        }
        public List<City> GetCities(int CountryId, int StateId)
        {
            List<City> Cities = new List<City>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("_spGetCountryStatesCities", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CountryId", CountryId);
                    cmd.Parameters.AddWithValue("@StateId", StateId);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (StateId > 0)
                        {
                            reader.NextResult();
                        }
                        while (reader.Read())
                        {

                            Cities.Add(new City
                            {
                                CityId = Convert.ToInt32(reader["CityId"]),
                                CityName = reader["CityName"].ToString()
                            });
                        }
                    }

                }
            }
            return Cities;
        }

        public int CreateOrder(Orders order)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("_spCreateOrder", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ProductId", order.ProductId);
                        cmd.Parameters.AddWithValue("@UserId", order.UserId);
                        cmd.Parameters.AddWithValue("@Quantity", order.Quantity);
                        cmd.Parameters.AddWithValue("@Discount", order.Discount);
                        cmd.Parameters.AddWithValue("@Tax", order.Tax);
                        cmd.Parameters.AddWithValue("@TotalPrice", order.TotalPrice);
                        cmd.Parameters.AddWithValue("@GrandTotal", order.GrandTotal);
                        cmd.Parameters.AddWithValue("@ShippingAddress", order.ShippingAddress);
                        cmd.Parameters.AddWithValue("@CountryId", order.CountryId);
                        cmd.Parameters.AddWithValue("@StateId", order.StateId);
                        cmd.Parameters.AddWithValue("@CityId", order.CityId);
                        cmd.Parameters.AddWithValue("@OrderDate", order.OrderDate);

                        var OrderId = new SqlParameter("@OrderId", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };
                        cmd.Parameters.Add(OrderId);

                        cmd.ExecuteNonQuery();

                        return (int)OrderId.Value;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error creating order: " + ex.Message, ex);
            }
        }

        public List<UserOrderDTO> GetUserOrders(int userId)
        {
            List<UserOrderDTO> orders = new List<UserOrderDTO>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand("_GetOrdersForUser", conn)) { 

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserId", userId);

                    using (SqlDataReader reader = cmd.ExecuteReader()) {

                        while (reader.Read())
                        {
                            orders.Add(
                                new UserOrderDTO
                                {
                                    OrderId = (int)reader["OrderId"],
                                    Quantity = (int)reader["Quantity"],
                                    TotalPrice = (decimal)reader["TotalPrice"],
                                    Discount = (decimal)reader["Discount"],
                                    Tax = (decimal)reader["Tax"],
                                    GrandTotal = (decimal)reader["GrandTotal"],
                                    ShippingAddress = reader["ShippingAddress"].ToString() ?? string.Empty,
                                    CountryName = (string)reader["CountryName"],
                                    StateName = (string)reader["StateName"],
                                    CityName = (string)reader["CityName"],
                                    OrderDate = ((DateTime)reader["OrderDate"]).ToString("yyyy-MM-dd"),
                                    ApprovalStatus = reader["ApprovalStatus"].ToString() ?? string.Empty,
                                    ApprovalDate = reader["ApprovalDate"] == DBNull.Value ? null: ((DateTime)reader["ApprovalDate"]).ToString("yyyy-MM-dd")
                                }
                           );
                        }
                    }

                }



            }
            return orders;
        }

        public OrderConfirmationDTO GetOrderConfirmation(int UserId, int OrderId)
        {
            OrderConfirmationDTO order = null;
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("_spGetOrderConfirmationById" , conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("UserId", UserId);
                    cmd.Parameters.AddWithValue("OrderId", OrderId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            order = new OrderConfirmationDTO
                            {
                                Quantity = (int)reader["Quantity"],
                                TotalPrice = (Decimal)reader["TotalPrice"],
                                Discount = (Decimal)reader["Discount"],
                                Tax = (Decimal)reader["Tax"],
                                GrandTotal = (Decimal)reader["GrandTotal"],
                                ShippingAddress = reader["ShippingAddress"].ToString(),
                                OrderDate = (DateTime)reader["OrderDate"],
                                ProductName = reader["ProductName"].ToString(),
                                Price = (Decimal)reader["Price"],
                                Description = reader["Description"].ToString(),
                                ImageUrl = reader["ImageUrl"].ToString()
                            };
                        }
                    }
                }
            }
            return order;
        }

        public bool UpdateOrder(UserOrderUpdateDTO u)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("_spUpdateOrder", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("OrderId", u.OrderId);
                        cmd.Parameters.AddWithValue("ShippingAddress", u.ShippingAddress);
                        conn.Open();
                        int rows = cmd.ExecuteNonQuery();
                        return rows > 0;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error updating shipping address: " + e.Message);

                return false;

            }
        }

        public bool DeleteOrder(int OrderId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("_spDeleteUserOrder", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("OrderId", OrderId);

                        conn.Open();
                        int rows = cmd.ExecuteNonQuery();
                        return rows > 0;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error Deleting Order: " + e.Message);
                return false;
            }
            
        }

        public bool ApproveOrRejectOrder(int OrderId, string status)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_ApproveOrRejectOrder", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("OrderId", OrderId);
                        cmd.Parameters.AddWithValue("status", status);

                        conn.Open();
                        int rows = cmd.ExecuteNonQuery();
                        return rows > 0;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error Updating Status: " + e.Message);
                return false;
            }
            
        }

        public List<StaticsDTO> GetStatics()
        {
            var s = new List<StaticsDTO>();

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand("spGetOrderStatisticsFiltered", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            s.Add(new StaticsDTO
                            {
                                MonthName = reader["MonthName"].ToString(),
                                MonthNumber = Convert.ToInt32(reader["MonthNumber"]),
                                YearValue = Convert.ToInt32(reader["YearValue"]),
                                ApprovalStatus = reader["ApprovalStatus"]?.ToString(),
                                OrdersTotal = Convert.ToInt32(reader["TotalOrders"])
                            });
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error Fetching Statistics: " + e.Message);
                return null;
            }

            return s;
        }

    }
}

using System.ComponentModel.DataAnnotations;

namespace ECOOMS.Models.DTO
{
    public class UserOrderDTO
    {
            public int OrderId { get; set; }
            public int Quantity { get; set; }
            public decimal TotalPrice { get; set; }
            public decimal Discount { get; set; }
            public decimal Tax { get; set; }
            public decimal GrandTotal { get; set; }
            public string ShippingAddress { get; set; }
            public string CountryName { get; set; }
            public string StateName { get; set; }
            public string CityName { get; set; }
            public string OrderDate {get; set;}
            public string ApprovalStatus {get; set;}
            public string? ApprovalDate {get; set;} 

        }
    }


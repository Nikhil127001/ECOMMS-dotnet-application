using System.ComponentModel.DataAnnotations;

namespace ECOOMS.Models
{
    public class Orders
    {
        [Key]
        public int OrderId { get; set; }

        [Required]
        public int ProductId {get; set;}

        [Required]
        public required string UserId { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Required]
        public decimal TotalPrice { get; set; }

        [Required]
        public decimal Discount { get; set; }

        [Required]
        public decimal Tax { get; set; }

        [Required]
        public decimal GrandTotal { get; set; }

        [Required]
        [StringLength(255, ErrorMessage ="Max length 255")]
        public string ShippingAddress { get; set; }

        [Required]
        public int CountryId { get; set; }

        [Required]
        public int StateId { get; set; }

        [Required]
        public int CityId { get; set; }

        [Required]
        public DateTime OrderDate { get; set; }

        [MaxLength(20)]
        public string ApprovalStatus { get; set; } = "Pending";

        public DateTime? ApprovalDate { get; set; } = null;

    }
}

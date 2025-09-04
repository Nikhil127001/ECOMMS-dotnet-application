using System.ComponentModel.DataAnnotations;

namespace ECOOMS.Models
{
    public class Products
    {
        [Key]
        public int ProductId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required, MaxLength(255)]
        public string Description { get; set; }

        [Required, MaxLength(255)]
        public string ImageUrl { get; set; }
    }
}

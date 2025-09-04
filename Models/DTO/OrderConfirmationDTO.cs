namespace ECOOMS.Models.DTO
{
    public class OrderConfirmationDTO
    {
        public int OrderId { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal Discount { get; set; }
        public decimal Tax { get; set; }
        public decimal GrandTotal { get; set; }
        public string ShippingAddress { get; set; }
        public string ProductName { get; set; }
        public Decimal Price { get; set; }
        public string Description { get; set; }
        public DateTime OrderDate { get; set; }
        public string ImageUrl { get; set; }
    }
}

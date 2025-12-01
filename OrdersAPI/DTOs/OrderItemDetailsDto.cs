namespace OrdersAPI.DTOs
{
    public class OrderItemDetailsDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }

        public string ProductName { get; set; } = default!;
        public decimal ProductPrice { get; set; }
    }
}

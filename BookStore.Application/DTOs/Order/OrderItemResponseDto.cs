namespace BookStore.Application.DTOs.Order
{
    public class OrderItemResponseDto
    {
        public string BookTitle { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
    }
}

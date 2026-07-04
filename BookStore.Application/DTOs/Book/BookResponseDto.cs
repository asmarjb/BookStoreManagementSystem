namespace BookStore.Application.DTOs.Book
{
    public class BookResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? ISBN { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int PublishYear { get; set; }
        public string AuthorName { get; set; } = string.Empty;
        public string GenreName { get; set; } = string.Empty;
    }
}

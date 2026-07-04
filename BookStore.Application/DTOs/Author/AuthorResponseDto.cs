namespace BookStore.Application.DTOs.Author
{
    public class AuthorResponseDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? Bio { get; set; }
        public DateTime? BirthDate { get; set; }
        public int BookCount { get; set; }
    }
}

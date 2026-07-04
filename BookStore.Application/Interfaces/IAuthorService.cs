using BookStore.Application.DTOs.Author;
using BookStore.Application.DTOs.Book;

namespace BookStore.Application.Interfaces
{
    public interface IAuthorService
    {
        Task<AuthorResponseDto> AddAsync(AuthorCreateDto dto);
        Task<IEnumerable<AuthorResponseDto>> GetAllAsync();
        Task<IEnumerable<BookResponseDto>> GetBooksByAuthorAsync(int authorId);
    }
}

using BookStore.Application.DTOs.Genre;

namespace BookStore.Application.Interfaces
{
    public interface IGenreService
    {
        Task<GenreResponseDto> AddAsync(GenreCreateDto dto);
        Task<IEnumerable<GenreResponseDto>> GetAllAsync();
    }
}

using BookStore.Application.DTOs.Book;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookStore.Application.Interfaces
{
    public interface IBookService
    {
        Task<BookResponseDto> AddAsync(BookCreateDto dto);
        Task<IEnumerable<BookResponseDto>> GetAllAsync();
        Task<IEnumerable<BookResponseDto>> SearchAsync(string? title, string? authorName, string? genreName);
        Task<BookResponseDto?> UpdateAsync(BookUpdateDto dto);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<BookResponseDto>> GetByGenreAsync(int genreId);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookStore.Domain.Entities;

namespace BookStore.Domain.Interfaces
{
    public interface IBookRepository
    {
        Task<IEnumerable<Book>> GetAllAsync();
        Task<Book?> GetByIdAsync(int id);
        Task<Book> AddAsync(Book book);
        void Update(Book book);
        void Remove(Book book);
        Task<int> SaveChangesAsync();

        Task<IEnumerable<Book>> GetByAuthorIdAsync(int authorId);
        Task<IEnumerable<Book>> GetByGenreIdAsync(int genreId);
        Task<IEnumerable<Book>> GetLowStockAsync(int threshold);
    }
}

using BookStore.Domain.Entities;
using BookStore.Domain.Interfaces;
using BookStore.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Infrastructure.Repositories;

public class BookRepository : Repository<Book>, IBookRepository
{
    public BookRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Book>> GetByAuthorIdAsync(int authorId) =>
        await Query().Where(b => b.AuthorId == authorId).ToListAsync();

    public async Task<IEnumerable<Book>> GetByGenreIdAsync(int genreId) =>
        await Query().Where(b => b.GenreId == genreId).ToListAsync();

    public async Task<IEnumerable<Book>> GetLowStockAsync(int threshold) =>
        await Query().Where(b => b.StockQuantity <= threshold).ToListAsync();
}
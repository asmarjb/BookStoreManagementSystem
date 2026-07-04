using AutoMapper;
using BookStore.Application.DTOs.Book;
using BookStore.Application.Interfaces;
using BookStore.Domain.Contracts;
using BookStore.Domain.Entities;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Application.Services;

public class BookService : IBookService
{
    private readonly IRepository<Book> _bookRepo;
    private readonly IMapper _mapper;
    private readonly IValidator<BookCreateDto> _createValidator;
    private readonly IValidator<BookUpdateDto> _updateValidator;

    public BookService(
        IRepository<Book> bookRepo,
        IMapper mapper,
        IValidator<BookCreateDto> createValidator,
        IValidator<BookUpdateDto> updateValidator)
    {
        _bookRepo = bookRepo;
        _mapper = mapper;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    public async Task<BookResponseDto> AddAsync(BookCreateDto dto)
    {
        await _createValidator.ValidateAndThrowAsync(dto);

        var book = _mapper.Map<Book>(dto);
        await _bookRepo.AddAsync(book);
        await _bookRepo.SaveChangesAsync();

        var saved = await _bookRepo.Query()
            .Include(b => b.Author)
            .Include(b => b.Genre)
            .FirstAsync(b => b.Id == book.Id);

        return _mapper.Map<BookResponseDto>(saved);
    }

    public async Task<IEnumerable<BookResponseDto>> GetAllAsync()
    {
        var books = await _bookRepo.Query()
            .Include(b => b.Author)
            .Include(b => b.Genre)
            .ToListAsync();

        return _mapper.Map<IEnumerable<BookResponseDto>>(books);
    }

    public async Task<IEnumerable<BookResponseDto>> SearchAsync(string? title, string? authorName, string? genreName)
    {
        var query = _bookRepo.Query()
            .Include(b => b.Author)
            .Include(b => b.Genre)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(title))
            query = query.Where(b => b.Title.ToLower().Contains(title.ToLower()));

        if (!string.IsNullOrWhiteSpace(authorName))
            query = query.Where(b => b.Author.FullName.ToLower().Contains(authorName.ToLower()));

        if (!string.IsNullOrWhiteSpace(genreName))
            query = query.Where(b => b.Genre.Name.ToLower().Contains(genreName.ToLower()));

        var result = await query.ToListAsync();
        return _mapper.Map<IEnumerable<BookResponseDto>>(result);
    }

    public async Task<BookResponseDto?> UpdateAsync(BookUpdateDto dto)
    {
        await _updateValidator.ValidateAndThrowAsync(dto);

        var book = await _bookRepo.GetByIdAsync(dto.Id);
        if (book is null) return null;

        book.Title = dto.Title;
        book.Price = dto.Price;
        book.StockQuantity = dto.StockQuantity;

        _bookRepo.Update(book);
        await _bookRepo.SaveChangesAsync();

        var updated = await _bookRepo.Query()
            .Include(b => b.Author)
            .Include(b => b.Genre)
            .FirstAsync(b => b.Id == book.Id);

        return _mapper.Map<BookResponseDto>(updated);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var book = await _bookRepo.GetByIdAsync(id);
        if (book is null) return false;

        _bookRepo.Remove(book);
        await _bookRepo.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<BookResponseDto>> GetByGenreAsync(int genreId)
    {
        var books = await _bookRepo.Query()
            .Include(b => b.Author)
            .Include(b => b.Genre)
            .Where(b => b.GenreId == genreId)
            .ToListAsync();

        return _mapper.Map<IEnumerable<BookResponseDto>>(books);
    }
}

using AutoMapper;
using BookStore.Application.DTOs.Author;
using BookStore.Application.DTOs.Book;
using BookStore.Application.Interfaces;
using BookStore.Domain.Contracts;
using BookStore.Domain.Entities;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Application.Services;

public class AuthorService : IAuthorService
{
    private readonly IRepository<Author> _authorRepo;
    private readonly IMapper _mapper;
    private readonly IValidator<AuthorCreateDto> _validator;

    public AuthorService(IRepository<Author> authorRepo, IMapper mapper, IValidator<AuthorCreateDto> validator)
    {
        _authorRepo = authorRepo;
        _mapper = mapper;
        _validator = validator;
    }

    public async Task<AuthorResponseDto> AddAsync(AuthorCreateDto dto)
    {
        await _validator.ValidateAndThrowAsync(dto);

        var author = _mapper.Map<Author>(dto);
        await _authorRepo.AddAsync(author);
        await _authorRepo.SaveChangesAsync();

        return _mapper.Map<AuthorResponseDto>(author);
    }

    public async Task<IEnumerable<AuthorResponseDto>> GetAllAsync()
    {
        var authors = await _authorRepo.Query().Include(a => a.Books).ToListAsync();
        return _mapper.Map<IEnumerable<AuthorResponseDto>>(authors);
    }

    public async Task<IEnumerable<BookResponseDto>> GetBooksByAuthorAsync(int authorId)
    {
        var author = await _authorRepo.Query()
            .Include(a => a.Books)
            .ThenInclude(b => b.Genre)
            .FirstOrDefaultAsync(a => a.Id == authorId);

        if (author is null) return Enumerable.Empty<BookResponseDto>();

        return author.Books.Select(b => new BookResponseDto
        {
            Id = b.Id,
            Title = b.Title,
            ISBN = b.ISBN,
            Price = b.Price,
            StockQuantity = b.StockQuantity,
            PublishYear = b.PublishYear,
            AuthorName = author.FullName,
            GenreName = b.Genre?.Name ?? string.Empty
        });
    }
}

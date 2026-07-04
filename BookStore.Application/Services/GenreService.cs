using AutoMapper;
using BookStore.Application.DTOs.Genre;
using BookStore.Application.Interfaces;
using BookStore.Domain.Contracts;
using BookStore.Domain.Entities;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Application.Services;

public class GenreService : IGenreService
{
    private readonly IRepository<Genre> _genreRepo;
    private readonly IMapper _mapper;
    private readonly IValidator<GenreCreateDto> _validator;

    public GenreService(IRepository<Genre> genreRepo, IMapper mapper, IValidator<GenreCreateDto> validator)
    {
        _genreRepo = genreRepo;
        _mapper = mapper;
        _validator = validator;
    }

    public async Task<GenreResponseDto> AddAsync(GenreCreateDto dto)
    {
        await _validator.ValidateAndThrowAsync(dto);

        var genre = _mapper.Map<Genre>(dto);
        await _genreRepo.AddAsync(genre);
        await _genreRepo.SaveChangesAsync();

        return _mapper.Map<GenreResponseDto>(genre);
    }

    public async Task<IEnumerable<GenreResponseDto>> GetAllAsync()
    {
        var genres = await _genreRepo.Query().Include(g => g.Books).ToListAsync();
        return _mapper.Map<IEnumerable<GenreResponseDto>>(genres);
    }
}

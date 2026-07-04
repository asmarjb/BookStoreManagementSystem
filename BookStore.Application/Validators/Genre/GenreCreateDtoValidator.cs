using BookStore.Application.DTOs.Genre;
using FluentValidation;

namespace BookStore.Application.Validators.Genre
{
    public class GenreCreateDtoValidator : AbstractValidator<GenreCreateDto>
    {
        public GenreCreateDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        }
    }
}

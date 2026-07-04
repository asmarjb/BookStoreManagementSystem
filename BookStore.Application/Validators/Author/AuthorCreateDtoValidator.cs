using BookStore.Application.DTOs.Author;
using FluentValidation;

namespace BookStore.Application.Validators.Author
{
    public class AuthorCreateDtoValidator : AbstractValidator<AuthorCreateDto>
    {
        public AuthorCreateDtoValidator()
        {
            RuleFor(x => x.FullName).NotEmpty().MaximumLength(150);
            RuleFor(x => x.BirthDate).LessThan(DateTime.UtcNow).When(x => x.BirthDate.HasValue);
        }
    }
}

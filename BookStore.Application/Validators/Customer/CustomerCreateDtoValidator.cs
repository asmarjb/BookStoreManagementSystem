using BookStore.Application.DTOs.Customer;
using FluentValidation;

namespace BookStore.Application.Validators.Customer
{
    public class CustomerCreateDtoValidator : AbstractValidator<CustomerCreateDto>
    {
        public CustomerCreateDtoValidator()
        {
            RuleFor(x => x.FullName).NotEmpty().MaximumLength(150);
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
        }
    }
}

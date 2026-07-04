using BookStore.Application.DTOs.Order;
using FluentValidation;

namespace BookStore.Application.Validators.Order
{
    public class OrderCreateDtoValidator : AbstractValidator<OrderCreateDto>
    {
        public OrderCreateDtoValidator()
        {
            RuleFor(x => x.CustomerId).GreaterThan(0);
            RuleFor(x => x.Items).NotEmpty().WithMessage("Sifarişdə ən azı 1 kitab olmalıdır.");
            RuleForEach(x => x.Items).SetValidator(new OrderItemCreateDtoValidator());
        }
    }
}

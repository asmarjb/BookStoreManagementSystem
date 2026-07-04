using AutoMapper;
using BookStore.Application.DTOs.Order;
using BookStore.Application.Interfaces;
using BookStore.Domain.Contracts;
using BookStore.Domain.Entities;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Application.Services;

public class OrderService : IOrderService
{
    private readonly IRepository<Order> _orderRepo;
    private readonly IRepository<Book> _bookRepo;
    private readonly IRepository<Customer> _customerRepo;
    private readonly IMapper _mapper;
    private readonly IValidator<OrderCreateDto> _validator;

    public OrderService(
        IRepository<Order> orderRepo,
        IRepository<Book> bookRepo,
        IRepository<Customer> customerRepo,
        IMapper mapper,
        IValidator<OrderCreateDto> validator)
    {
        _orderRepo = orderRepo;
        _bookRepo = bookRepo;
        _customerRepo = customerRepo;
        _mapper = mapper;
        _validator = validator;
    }

    public async Task<OrderResponseDto> CreateOrderAsync(OrderCreateDto dto)
    {
        await _validator.ValidateAndThrowAsync(dto);

        var customer = await _customerRepo.GetByIdAsync(dto.CustomerId)
            ?? throw new InvalidOperationException("Müştəri tapılmadı.");

        var order = new Order
        {
            CustomerId = customer.Id,
            OrderDate = DateTime.UtcNow,
        };

        decimal total = 0;

        foreach (var item in dto.Items)
        {
            var book = await _bookRepo.GetByIdAsync(item.BookId)
                ?? throw new InvalidOperationException($"Kitab tapılmadı (Id: {item.BookId}).");

            if (book.StockQuantity < item.Quantity)
                throw new InvalidOperationException($"'{book.Title}' üçün kifayət qədər stok yoxdur. Mövcud: {book.StockQuantity}");

            book.StockQuantity -= item.Quantity;
            _bookRepo.Update(book);

            var orderItem = new OrderItem
            {
                BookId = book.Id,
                Quantity = item.Quantity,
                UnitPrice = book.Price
            };

            total += orderItem.Quantity * orderItem.UnitPrice;
            order.OrderItems.Add(orderItem);
        }

        order.TotalAmount = total;

        await _orderRepo.AddAsync(order);
        await _orderRepo.SaveChangesAsync();

        var saved = await _orderRepo.Query()
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Book)
            .FirstAsync(o => o.Id == order.Id);

        return _mapper.Map<OrderResponseDto>(saved);
    }

    public async Task<IEnumerable<OrderResponseDto>> GetOrdersByCustomerAsync(int customerId)
    {
        var orders = await _orderRepo.Query()
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Book)
            .Where(o => o.CustomerId == customerId)
            .ToListAsync();

        return _mapper.Map<IEnumerable<OrderResponseDto>>(orders);
    }

    public async Task<IEnumerable<OrderResponseDto>> GetAllAsync()
    {
        var orders = await _orderRepo.Query()
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Book)
            .ToListAsync();

        return _mapper.Map<IEnumerable<OrderResponseDto>>(orders);
    }
}

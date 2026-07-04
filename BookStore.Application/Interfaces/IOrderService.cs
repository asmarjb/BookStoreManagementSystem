using BookStore.Application.DTOs.Order;

namespace BookStore.Application.Interfaces
{
    public interface IOrderService
    {
        Task<OrderResponseDto> CreateOrderAsync(OrderCreateDto dto);
        Task<IEnumerable<OrderResponseDto>> GetOrdersByCustomerAsync(int customerId);
        Task<IEnumerable<OrderResponseDto>> GetAllAsync();
    }
}

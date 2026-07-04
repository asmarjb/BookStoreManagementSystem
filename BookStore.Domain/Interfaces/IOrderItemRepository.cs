using BookStore.Domain.Entities;

namespace BookStore.Domain.Interfaces;

public interface IOrderItemRepository
{
    Task<IEnumerable<OrderItem>> GetAllAsync();
    Task<OrderItem?> GetByIdAsync(int id);
    Task<OrderItem> AddAsync(OrderItem orderItem);
    void Update(OrderItem orderItem);
    void Remove(OrderItem orderItem);
    Task<int> SaveChangesAsync();
}
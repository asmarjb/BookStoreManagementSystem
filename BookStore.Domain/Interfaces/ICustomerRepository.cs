using BookStore.Domain.Entities;

namespace BookStore.Domain.Interfaces;

public interface ICustomerRepository
{
    Task<IEnumerable<Customer>> GetAllAsync();
    Task<Customer?> GetByIdAsync(int id);
    Task<Customer> AddAsync(Customer customer);
    void Update(Customer customer);
    void Remove(Customer customer);
    Task<int> SaveChangesAsync();
}

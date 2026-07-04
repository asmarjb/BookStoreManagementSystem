using BookStore.Application.DTOs.Customer;

namespace BookStore.Application.Interfaces
{
    public interface ICustomerService
    {
        Task<CustomerResponseDto> AddAsync(CustomerCreateDto dto);
        Task<IEnumerable<CustomerResponseDto>> GetAllAsync();
    }
}

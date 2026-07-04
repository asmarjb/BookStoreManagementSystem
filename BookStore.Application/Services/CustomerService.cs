using AutoMapper;
using BookStore.Application.DTOs.Customer;
using BookStore.Application.Interfaces;
using BookStore.Domain.Contracts;
using BookStore.Domain.Entities;
using FluentValidation;

namespace BookStore.Application.Services;

public class CustomerService : ICustomerService
{
    private readonly IRepository<Customer> _customerRepo;
    private readonly IMapper _mapper;
    private readonly IValidator<CustomerCreateDto> _validator;

    public CustomerService(IRepository<Customer> customerRepo, IMapper mapper, IValidator<CustomerCreateDto> validator)
    {
        _customerRepo = customerRepo;
        _mapper = mapper;
        _validator = validator;
    }

    public async Task<CustomerResponseDto> AddAsync(CustomerCreateDto dto)
    {
        await _validator.ValidateAndThrowAsync(dto);

        var customer = _mapper.Map<Customer>(dto);
        await _customerRepo.AddAsync(customer);
        await _customerRepo.SaveChangesAsync();

        return _mapper.Map<CustomerResponseDto>(customer);
    }

    public async Task<IEnumerable<CustomerResponseDto>> GetAllAsync()
    {
        var customers = await _customerRepo.GetAllAsync();
        return _mapper.Map<IEnumerable<CustomerResponseDto>>(customers);
    }
}


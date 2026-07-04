using AutoMapper;
using BookStore.Application.DTOs.Book;
using BookStore.Application.DTOs.Author;
using BookStore.Application.DTOs.Genre;
using BookStore.Application.DTOs.Customer;
using BookStore.Application.DTOs.Order;
using BookStore.Domain.Entities;

namespace BookStore.Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Book
        CreateMap<BookCreateDto, Book>();
        CreateMap<Book, BookResponseDto>()
            .ForMember(dest => dest.AuthorName, opt => opt.MapFrom(src => src.Author.FullName))
            .ForMember(dest => dest.GenreName, opt => opt.MapFrom(src => src.Genre.Name));

        // Author
        CreateMap<AuthorCreateDto, Author>();
        CreateMap<Author, AuthorResponseDto>()
            .ForMember(dest => dest.BookCount, opt => opt.MapFrom(src => src.Books.Count));

        // Genre
        CreateMap<GenreCreateDto, Genre>();
        CreateMap<Genre, GenreResponseDto>()
            .ForMember(dest => dest.BookCount, opt => opt.MapFrom(src => src.Books.Count));

        // Customer
        CreateMap<CustomerCreateDto, Customer>();
        CreateMap<Customer, CustomerResponseDto>();

        // Order
        CreateMap<Order, OrderResponseDto>()
            .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.Customer.FullName))
            .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.OrderItems));

        CreateMap<OrderItem, OrderItemResponseDto>()
            .ForMember(dest => dest.BookTitle, opt => opt.MapFrom(src => src.Book.Title))
            .ForMember(dest => dest.LineTotal, opt => opt.MapFrom(src => src.Quantity * src.UnitPrice));
    }
}

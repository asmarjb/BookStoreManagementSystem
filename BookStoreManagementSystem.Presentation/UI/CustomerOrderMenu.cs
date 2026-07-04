using BookStore.Application.DTOs.Customer;
using BookStore.Application.DTOs.Order;
using BookStore.Application.Interfaces;
using FluentValidation;

namespace BookStore.ConsoleApp.UI;

public class CustomerOrderMenu
{
    private readonly ICustomerService _customerService;
    private readonly IOrderService _orderService;
    private readonly IBookService _bookService;

    public CustomerOrderMenu(ICustomerService customerService, IOrderService orderService, IBookService bookService)
    {
        _customerService = customerService;
        _orderService = orderService;
        _bookService = bookService;
    }

    public async Task ShowAsync()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== CUSTOMERS AND ORDERS ===");
            Console.WriteLine("4.1 Customer Registration");
            Console.WriteLine("4.2 New Order");
            Console.WriteLine("4.3 View Orders");
            Console.WriteLine("0. Back");
            var choice = ConsoleHelper.ReadString("Choice: ");
            Console.WriteLine();

            try
            {
                switch (choice)
                {
                    case "4.1": await RegisterCustomerAsync(); break;
                    case "4.2": await CreateOrderAsync(); break;
                    case "4.3": await ViewOrdersAsync(); break;
                    case "0": return;
                    default: ConsoleHelper.WriteError("Invalid choice."); break;
                }
            }
            catch (ValidationException ex)
            {
                ConsoleHelper.HandleValidationException(ex);
            }
            catch (Exception ex)
            {
                ConsoleHelper.WriteError(ex.Message);
            }

            ConsoleHelper.Pause();
        }
    }

    private async Task RegisterCustomerAsync()
    {
        var dto = new CustomerCreateDto
        {
            FullName = ConsoleHelper.ReadString("Full Name: "),
            Email = ConsoleHelper.ReadString("E-mail: "),
            Phone = ConsoleHelper.ReadString("Phone (optional): ", allowEmpty: true),
            Address = ConsoleHelper.ReadString("Address (optional): ", allowEmpty: true)
        };

        var result = await _customerService.AddAsync(dto);
        ConsoleHelper.WriteSuccess($"Customer registered: {result.FullName} (Id: {result.Id})");
    }

    private async Task CreateOrderAsync()
    {
        var customers = (await _customerService.GetAllAsync()).ToList();
        if (!customers.Any())
        {
            ConsoleHelper.WriteError("You must first register at least 1 customer.");
            return;
        }

        Console.WriteLine("Available customers:");
        foreach (var c in customers)
            Console.WriteLine($"  [{c.Id}] {c.FullName} ({c.Email})");

        var customerId = ConsoleHelper.ReadInt("Customer ID: ");

        var books = (await _bookService.GetAllAsync()).ToList();
        if (!books.Any())
        {
            ConsoleHelper.WriteError("There are no books in the system.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine("Available books:");
        foreach (var b in books)
            Console.WriteLine($"  [{b.Id}] {b.Title} - {b.Price:0.00} AZN (Stock: {b.StockQuantity})");

        var items = new List<OrderItemCreateDto>();
        Console.WriteLine();
        Console.WriteLine("Add books to the order. Enter '0' for the Book ID to finish.");

        while (true)
        {
            var bookId = ConsoleHelper.ReadInt("Book ID (enter 0 to finish): ");
            if (bookId == 0) break;

            var quantity = ConsoleHelper.ReadInt("Quantity: ");
            items.Add(new OrderItemCreateDto { BookId = bookId, Quantity = quantity });
        }

        if (!items.Any())
        {
            ConsoleHelper.WriteError("No books were added to the order.");
            return;
        }

        var dto = new OrderCreateDto { CustomerId = customerId, Items = items };
        var result = await _orderService.CreateOrderAsync(dto);

        ConsoleHelper.WriteSuccess($"Order created! Order Id: {result.Id}, Total Amount: {result.TotalAmount:0.00} AZN");
    }

    private async Task ViewOrdersAsync()
    {
        var customers = (await _customerService.GetAllAsync()).ToList();
        if (!customers.Any())
        {
            ConsoleHelper.WriteInfo("There are no customers in the system.");
            return;
        }

        Console.WriteLine("Available customers:");
        foreach (var c in customers)
            Console.WriteLine($"  [{c.Id}] {c.FullName}");

        var customerId = ConsoleHelper.ReadInt("Enter the ID of the customer to view orders: ");
        var orders = (await _orderService.GetOrdersByCustomerAsync(customerId)).ToList();
        if (!orders.Any())
        {
            ConsoleHelper.WriteInfo("This customer has no orders.");
            return;
        }

        foreach (var order in orders)
        {
            Console.WriteLine();
            Console.WriteLine($"Order #{order.Id} | Date: {order.OrderDate:yyyy-MM-dd HH:mm} | Customer: {order.CustomerName}");
            Console.WriteLine("  Books:");
            foreach (var item in order.Items)
                Console.WriteLine($"    - {item.BookTitle} x{item.Quantity} = {item.LineTotal:0.00} AZN");
            Console.WriteLine($"  Total Amount: {order.TotalAmount:0.00} AZN");
        }
    }
}
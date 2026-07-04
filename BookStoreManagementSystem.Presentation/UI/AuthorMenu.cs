using BookStore.Application.DTOs.Author;
using BookStore.Application.Interfaces;
using FluentValidation;

namespace BookStore.ConsoleApp.UI;

public class AuthorMenu
{
    private readonly IAuthorService _authorService;

    public AuthorMenu(IAuthorService authorService)
    {
        _authorService = authorService;
    }

    public async Task ShowAsync()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== AUTHORS ===");
            Console.WriteLine("2.1 Add New Author");
            Console.WriteLine("2.2 List Authors");
            Console.WriteLine("2.3 Show Author's Books");
            Console.WriteLine("0. Back");

            var choice = ConsoleHelper.ReadString("Choice: ");
            Console.WriteLine();

            try
            {
                switch (choice)
                {
                    case "2.1": await AddAuthorAsync(); break;
                    case "2.2": await ListAuthorsAsync(); break;
                    case "2.3": await ShowAuthorBooksAsync(); break;
                    case "0": return;
                    default: ConsoleHelper.WriteError("Wrong choice."); break;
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

    private async Task AddAuthorAsync()
    {
        var dto = new AuthorCreateDto
        {
            FullName = ConsoleHelper.ReadString("Full Name: "),
            Bio = ConsoleHelper.ReadString("Bio (optional): ", allowEmpty: true),
            BirthDate = ConsoleHelper.ReadOptionalDate("Birth Date (YYYY-MM-DD, optional): ")
        };

        var result = await _authorService.AddAsync(dto);
        ConsoleHelper.WriteSuccess($"Author added: {result.FullName} (Id: {result.Id})");
    }

    private async Task ListAuthorsAsync()
    {
        var authors = await _authorService.GetAllAsync();
        Console.WriteLine($"{"ID",-4}{"Ad",-25}{"Kitab sayı",-10}");
        Console.WriteLine(new string('-', 45));
        foreach (var a in authors)
            Console.WriteLine($"{a.Id,-4}{a.FullName,-25}{a.BookCount,-10}");
    }

    private async Task ShowAuthorBooksAsync()
    {
        await ListAuthorsAsync();
        var id = ConsoleHelper.ReadInt("Müəllifin ID-si: ");

        var books = await _authorService.GetBooksByAuthorAsync(id);
        if (!books.Any())
        {
            ConsoleHelper.WriteInfo("This author has no books.");
            return;
        }

        Console.WriteLine();
        foreach (var b in books)
            Console.WriteLine($"  - {b.Title} | {b.GenreName} | {b.Price:0.00} AZN | Stok: {b.StockQuantity}");
    }
}
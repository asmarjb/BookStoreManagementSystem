using BookStore.Application.DTOs.Genre;
using BookStore.Application.Interfaces;
using FluentValidation;

namespace BookStore.ConsoleApp.UI;

public class GenreMenu
{
    private readonly IGenreService _genreService;
    private readonly IBookService _bookService;

    public GenreMenu(IGenreService genreService, IBookService bookService)
    {
        _genreService = genreService;
        _bookService = bookService;
    }

    public async Task ShowAsync()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== GENRES ===");
            Console.WriteLine("3.1 Add New Genre");
            Console.WriteLine("3.2 List Genres");
            Console.WriteLine("3.3 Show Books by Genre");
            Console.WriteLine("0. Back");
            var choice = ConsoleHelper.ReadString("Choice: ");
            Console.WriteLine();

            try
            {
                switch (choice)
                {
                    case "3.1": await AddGenreAsync(); break;
                    case "3.2": await ListGenresAsync(); break;
                    case "3.3": await ShowBooksByGenreAsync(); break;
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

    private async Task AddGenreAsync()
    {
        var dto = new GenreCreateDto
        {
            Name = ConsoleHelper.ReadString("Genre Name: "),
            Description = ConsoleHelper.ReadString("Description (optional): ", allowEmpty: true)
        };

        var result = await _genreService.AddAsync(dto);
        ConsoleHelper.WriteSuccess($"Genre added: {result.Name} (Id: {result.Id})");
    }

    private async Task ListGenresAsync()
    {
        var genres = await _genreService.GetAllAsync();
        Console.WriteLine($"{"ID",-4}{"Name",-20}{"Book Count",-10}");
        Console.WriteLine(new string('-', 40));
        foreach (var g in genres)
            Console.WriteLine($"{g.Id,-4}{g.Name,-20}{g.BookCount,-10}");
    }

    private async Task ShowBooksByGenreAsync()
    {
        await ListGenresAsync();
        var id = ConsoleHelper.ReadInt("Genre ID: ");

        var books = await _bookService.GetByGenreAsync(id);
        if (!books.Any())
        {
            ConsoleHelper.WriteInfo("There are no books in this genre.");
            return;
        }

        Console.WriteLine();
        foreach (var b in books)
            Console.WriteLine($"  - {b.Title} | {b.AuthorName} | {b.Price:0.00} AZN | Stok: {b.StockQuantity}");
    }
}
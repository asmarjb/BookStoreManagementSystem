using BookStore.Application.DTOs.Author;
using BookStore.Application.DTOs.Book;
using BookStore.Application.DTOs.Genre;
using BookStore.Application.Interfaces;
using FluentValidation;

namespace BookStore.ConsoleApp.UI;

public class BookMenu
{
    private readonly IBookService _bookService;
    private readonly IAuthorService _authorService;
    private readonly IGenreService _genreService;

    public BookMenu(IBookService bookService, IAuthorService authorService, IGenreService genreService)
    {
        _bookService = bookService;
        _authorService = authorService;
        _genreService = genreService;
    }

    public async Task ShowAsync()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== BOOKS ===");
            Console.WriteLine("1.1 Add New Book");
            Console.WriteLine("1.2 List Books");
            Console.WriteLine("1.3 Search Books");
            Console.WriteLine("1.4 Edit Book");
            Console.WriteLine("1.5 Delete Book");
            Console.WriteLine("0. Back");

            var choice = ConsoleHelper.ReadString("Choice: ");
            Console.WriteLine();

            try
            {
                switch (choice)
                {
                    case "1.1": await AddBookAsync(); break;
                    case "1.2": await ListBooksAsync(); break;
                    case "1.3": await SearchBooksAsync(); break;
                    case "1.4": await EditBookAsync(); break;
                    case "1.5": await DeleteBookAsync(); break;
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

    private async Task AddBookAsync()
    {
        var authors = (await _authorService.GetAllAsync()).ToList();
        var genres = (await _genreService.GetAllAsync()).ToList();

        if (!authors.Any() || !genres.Any())
        {
            ConsoleHelper.WriteError("To add a book, you must first create at least 1 author and 1 genre.");
            return;
        }

        Console.WriteLine("Available authors:");
        PrintAuthors(authors);
        var authorId = ConsoleHelper.ReadInt("Author ID: ");

        Console.WriteLine("Available genres:");
        PrintGenres(genres);
        var genreId = ConsoleHelper.ReadInt("Genre ID: ");

        var dto = new BookCreateDto
        {
            Title = ConsoleHelper.ReadString("Book title: "),
            ISBN = ConsoleHelper.ReadString("ISBN (optional): ", allowEmpty: true),
            Price = ConsoleHelper.ReadDecimal("Price: "),
            StockQuantity = ConsoleHelper.ReadInt("Stock quantity: "),
            PublishYear = ConsoleHelper.ReadInt("Publish year: "),
            AuthorId = authorId,
            GenreId = genreId
        };

        var result = await _bookService.AddAsync(dto);
        ConsoleHelper.WriteSuccess($"Book added: {result.Title} (Id: {result.Id})");
    }

    private async Task ListBooksAsync()
    {
        var books = await _bookService.GetAllAsync();
        PrintBooks(books);
    }

    private async Task SearchBooksAsync()
    {
        Console.WriteLine("Enter search criteria (leave blank to skip):");
        var title = ConsoleHelper.ReadString("Title: ", allowEmpty: true);
        var author = ConsoleHelper.ReadString("Author: ", allowEmpty: true);
        var genre = ConsoleHelper.ReadString("Genre: ", allowEmpty: true);

        var books = await _bookService.SearchAsync(
            string.IsNullOrWhiteSpace(title) ? null : title,
            string.IsNullOrWhiteSpace(author) ? null : author,
            string.IsNullOrWhiteSpace(genre) ? null : genre);

        PrintBooks(books);
    }

    private async Task EditBookAsync()
    {
        await ListBooksAsync();
        var id = ConsoleHelper.ReadInt("ID of the book to edit: ");

        var dto = new BookUpdateDto
        {
            Id = id,
            Title = ConsoleHelper.ReadString("New title: "),
            Price = ConsoleHelper.ReadDecimal("New price: "),
            StockQuantity = ConsoleHelper.ReadInt("New stock quantity: ")
        };

        var result = await _bookService.UpdateAsync(dto);
        if (result is null)
        {
            ConsoleHelper.WriteError("Book not found.");
            return;
        }

        ConsoleHelper.WriteSuccess($"Book updated: {result.Title}");
    }

    private async Task DeleteBookAsync()
    {
        await ListBooksAsync();
        var id = ConsoleHelper.ReadInt("ID of the book to delete: ");

        var deleted = await _bookService.DeleteAsync(id);
        if (deleted)
            ConsoleHelper.WriteSuccess("Book deleted.");
        else
            ConsoleHelper.WriteError("Book not found.");
    }

    private static void PrintBooks(IEnumerable<BookResponseDto> books)
    {
        Console.WriteLine();
        Console.WriteLine($"{"ID",-4}{"Ad",-30}{"Müəllif",-20}{"Janr",-15}{"Qiymət",-10}{"Stok",-6}{"İl",-6}");
        Console.WriteLine(new string('-', 95));
        foreach (var b in books)
        {
            Console.WriteLine($"{b.Id,-4}{Truncate(b.Title, 28),-30}{Truncate(b.AuthorName, 18),-20}{Truncate(b.GenreName, 13),-15}{b.Price,-10:0.00}{b.StockQuantity,-6}{b.PublishYear,-6}");
        }
    }

    private static void PrintAuthors(IEnumerable<AuthorResponseDto> authors)
    {
        foreach (var a in authors)
            Console.WriteLine($"  [{a.Id}] {a.FullName}");
    }

    private static void PrintGenres(IEnumerable<GenreResponseDto> genres)
    {
        foreach (var g in genres)
            Console.WriteLine($"  [{g.Id}] {g.Name}");
    }

    private static string Truncate(string value, int maxLength) =>
        value.Length <= maxLength ? value : value[..maxLength];
}
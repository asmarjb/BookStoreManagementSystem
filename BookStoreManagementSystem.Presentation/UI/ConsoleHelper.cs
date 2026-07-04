using FluentValidation;

namespace BookStore.ConsoleApp.UI;

public static class ConsoleHelper
{
    public static string ReadString(string prompt, bool allowEmpty = false)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine()?.Trim() ?? string.Empty;
            if (!allowEmpty && string.IsNullOrWhiteSpace(input))
            {
                WriteError("This field cannot be empty.");
                continue;
            }
            return input;
        }
    }

    public static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out var value))
                return value;

            WriteError("Please enter a valid number.");
        }
    }

    public static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (decimal.TryParse(Console.ReadLine(), out var value))
                return value;

            WriteError("Please enter a valid number (e.g., 12.50).");
        }
    }

    public static DateTime? ReadOptionalDate(string prompt)
    {
        Console.Write(prompt);
        var input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input)) return null;
        return DateTime.TryParse(input, out var date) ? date : null;
    }

    public static void WriteError(string message)
    {
        var prev = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[ERROR] {message}");
        Console.ForegroundColor = prev;
    }

    public static void WriteSuccess(string message)
    {
        var prev = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[OK] {message}");
        Console.ForegroundColor = prev;
    }

    public static void WriteInfo(string message)
    {
        var prev = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(message);
        Console.ForegroundColor = prev;
    }

    public static void HandleValidationException(ValidationException ex)
    {
        WriteError("There are errors in the entered data:");
        foreach (var error in ex.Errors)
        {
            Console.WriteLine($"   - {error.ErrorMessage}");
        }
    }

    public static void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }
}
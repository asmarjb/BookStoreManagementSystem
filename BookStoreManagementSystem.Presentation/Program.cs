using BookStore.Application;
using BookStore.ConsoleApp.UI;
using BookStore.Infrastructure;
using BookStore.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

Console.OutputEncoding = System.Text.Encoding.UTF8;

IConfiguration configuration;
try
{
    configuration = new ConfigurationBuilder()
        .SetBasePath(AppContext.BaseDirectory)
        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
        .Build();
}
catch (Exception ex)
{
    ConsoleHelper.WriteError($"appsettings.json file not found or unreadable: {ex.Message}");
    ConsoleHelper.WriteInfo($"Searched location: {AppContext.BaseDirectory}");
    ConsoleHelper.WriteInfo("Ensure the appsettings.json file is copied to the bin/Debug/net8.0/ directory.");
    return;
}

var services = new ServiceCollection();
services.AddSingleton<IConfiguration>(configuration);
services.AddLogging();                    
services.AddApplicationServices();
services.AddInfrastructureServices(configuration);

services.AddScoped<BookMenu>();
services.AddScoped<AuthorMenu>();
services.AddScoped<GenreMenu>();
services.AddScoped<CustomerOrderMenu>();

var provider = services.BuildServiceProvider();


using (var scope = provider.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        db.Database.Migrate();
    }
    catch (Exception ex)
    {
        ConsoleHelper.WriteError($"Failed to connect to the database: {ex.Message}");
        ConsoleHelper.WriteInfo("Check the connection string in the appsettings.json file.");
    }
}

await RunMainMenuAsync(provider);

async Task RunMainMenuAsync(ServiceProvider provider)
{
    while (true)
    {
        Console.Clear();
        Console.WriteLine("*** BOOKSTORE SYSTEM ***");
        Console.WriteLine("1. Books");
        Console.WriteLine("2. Authors");
        Console.WriteLine("3. Genres");
        Console.WriteLine("4. Customers and Orders");
        Console.WriteLine("0. Exit");

        var choice = ConsoleHelper.ReadString("Choice: ");

        using var scope = provider.CreateScope();

        switch (choice)
        {
            case "1":
                await scope.ServiceProvider.GetRequiredService<BookMenu>().ShowAsync();
                break;
            case "2":
                await scope.ServiceProvider.GetRequiredService<AuthorMenu>().ShowAsync();
                break;
            case "3":
                await scope.ServiceProvider.GetRequiredService<GenreMenu>().ShowAsync();
                break;
            case "4":
                await scope.ServiceProvider.GetRequiredService<CustomerOrderMenu>().ShowAsync();
                break;
            case "0":
                Console.WriteLine("Exiting...");
                return;
            default:
                ConsoleHelper.WriteError("Wrong choice, try again.");
                ConsoleHelper.Pause();
                break;
        }
    }
}
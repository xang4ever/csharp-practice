using System.Globalization;
using System.Text;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Practice.DataAccess.Data;
using Practice.DataAccess.Models;
using Practice.DataAccess.Repositories;

CultureInfo.CurrentCulture = new CultureInfo("ru-RU");
Console.OutputEncoding = Encoding.UTF8;

// Строка подключения берётся из appsettings.json встроенными средствами конфигурации .NET.
var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false)
    .Build();

var connectionString = configuration.GetConnectionString("MusicLibrary");

if (string.IsNullOrWhiteSpace(connectionString))
{
    Console.WriteLine("Строка подключения MusicLibrary не найдена в appsettings.json.");

    return;
}

var efOptions = new DbContextOptionsBuilder<MusicLibraryContext>()
    .UseSqlServer(connectionString)
    .Options;

try
{
    await RunScenarioAsync("ADO.NET", new AdoNetAlbumRepository(connectionString));
    await RunScenarioAsync("Entity Framework", new EfAlbumRepository(efOptions));
}
catch (Exception ex) when (ex is SqlException || ex is DbUpdateException)
{
    Console.WriteLine($"Ошибка работы с БД: {ex.Message}");
}

static async Task RunScenarioAsync(string title, IAlbumRepository repository)
{
    // Исполнитель с ArtistId = 6 (Yung Lean): в исходных данных у него нет альбомов.
    const int demoArtistId = 6;

    Console.WriteLine($"=== {title} ===");

    var countBefore = (await repository.GetAllAsync()).Count;
    Console.WriteLine($"Альбомов до: {countBefore}.");

    // Create.
    var album = new Album
    {
        ArtistId = demoArtistId,
        Title = $"Демо-альбом {title}",
        ReleaseDate = new DateTime(2026, 12, 7),
        Price = 1990.50m,
        IsLimitedEdition = false
    };

    var albumId = await repository.CreateAsync(album);
    Console.WriteLine($"Создан альбом, id = {albumId}.");

    // Read.
    var loaded = await repository.GetByIdAsync(albumId);
    Console.WriteLine($"Прочитан: {Describe(loaded)}");

    // Update.
    if (loaded is not null)
    {
        loaded.Title = $"{loaded.Title} (обновлён)";
        loaded.Price = 2490.00m;
        loaded.IsLimitedEdition = true;

        var isUpdated = await repository.UpdateAsync(loaded);
        Console.WriteLine($"Обновлён: {isUpdated}.");
    }

    var afterUpdate = await repository.GetByIdAsync(albumId);
    Console.WriteLine($"После обновления: {Describe(afterUpdate)}");

    // Delete.
    var isDeleted = await repository.DeleteAsync(albumId);
    Console.WriteLine($"Удалён: {isDeleted}.");

    var afterDelete = await repository.GetByIdAsync(albumId);
    Console.WriteLine($"После удаления запись найдена: {afterDelete is not null}.");

    var countAfter = (await repository.GetAllAsync()).Count;
    Console.WriteLine($"Альбомов после: {countAfter}.");
    Console.WriteLine();
}

static string Describe(Album? album)
{
    return album is null
        ? "нет данных"
        : $"{album.Title} | исполнитель {album.ArtistId} | {album.Price:F2} руб. "
            + $"| выпущен {album.ReleaseDate:dd.MM.yyyy} | лимитированный: {album.IsLimitedEdition}";
}
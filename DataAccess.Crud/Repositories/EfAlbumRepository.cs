using Microsoft.EntityFrameworkCore;
using Practice.DataAccess.Data;
using Practice.DataAccess.Models;

namespace Practice.DataAccess.Repositories;

/// <summary>
/// Реализация CRUD для альбомов через Entity Framework.
/// </summary>
public sealed class EfAlbumRepository : IAlbumRepository
{
    private readonly DbContextOptions<MusicLibraryContext> _options;

    /// <summary>
    /// Создаёт репозиторий.
    /// </summary>
    /// <param name="options">Параметры контекста.</param>
    public EfAlbumRepository(DbContextOptions<MusicLibraryContext> options)
    {
        _options = options;
    }

    /// <inheritdoc />
    public async Task<Guid> CreateAsync(Album album)
    {
        await using var context = new MusicLibraryContext(_options);

        context.Albums.Add(album);
        await context.SaveChangesAsync();

        // После сохранения EF записывает в объект GUID, созданный базой.
        return album.AlbumId;
    }

    /// <inheritdoc />
    public async Task<Album?> GetByIdAsync(Guid albumId)
    {
        await using var context = new MusicLibraryContext(_options);

        // AsNoTracking: только чтение, отслеживание изменений не нужно.
        return await context.Albums
            .AsNoTracking()
            .FirstOrDefaultAsync(album => album.AlbumId == albumId);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Album>> GetAllAsync()
    {
        await using var context = new MusicLibraryContext(_options);

        return await context.Albums
            .AsNoTracking()
            .OrderBy(album => album.ReleaseDate)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<bool> UpdateAsync(Album album)
    {
        await using var context = new MusicLibraryContext(_options);

        var existing = await context.Albums.FindAsync(album.AlbumId);

        if (existing is null)
        {
            return false;
        }

        // EF отслеживает изменения и сам сформирует UPDATE только для изменённых полей.
        existing.ArtistId = album.ArtistId;
        existing.Title = album.Title;
        existing.ReleaseDate = album.ReleaseDate;
        existing.Price = album.Price;
        existing.IsLimitedEdition = album.IsLimitedEdition;

        await context.SaveChangesAsync();

        return true;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(Guid albumId)
    {
        await using var context = new MusicLibraryContext(_options);

        var existing = await context.Albums.FindAsync(albumId);

        if (existing is null)
        {
            return false;
        }

        context.Albums.Remove(existing);
        await context.SaveChangesAsync();

        return true;
    }
}
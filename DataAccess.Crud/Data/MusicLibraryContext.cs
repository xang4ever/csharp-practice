using Microsoft.EntityFrameworkCore;
using Practice.DataAccess.Models;

namespace Practice.DataAccess.Data;

/// <summary>
/// Контекст Entity Framework для базы MusicLibrary.
/// </summary>
public sealed class MusicLibraryContext : DbContext
{
    /// <summary>
    /// Создаёт контекст.
    /// </summary>
    /// <param name="options">Параметры контекста.</param>
    public MusicLibraryContext(DbContextOptions<MusicLibraryContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// Альбомы.
    /// </summary>
    public DbSet<Album> Albums => Set<Album>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // База уже создана SQL-скриптами, поэтому только описываем соответствие таблице.
        modelBuilder.Entity<Album>(builder =>
        {
            builder.ToTable("Albums", "dbo");
            builder.HasKey(album => album.AlbumId);

            // GUID создаёт база (DEFAULT NEWID()), а не приложение.
            builder.Property(album => album.AlbumId)
                .HasDefaultValueSql("NEWID()");

            builder.Property(album => album.Title)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(album => album.ReleaseDate)
                .HasColumnType("date");

            builder.Property(album => album.Price)
                .HasPrecision(8, 2);
        });
    }
}
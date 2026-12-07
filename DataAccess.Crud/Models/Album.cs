namespace Practice.DataAccess.Models;

/// <summary>
/// Альбом музыкальной библиотеки.
/// </summary>
public sealed class Album
{
    /// <summary>
    /// Идентификатор альбома (GUID).
    /// </summary>
    public Guid AlbumId { get; set; }

    /// <summary>
    /// Идентификатор исполнителя.
    /// </summary>
    public int ArtistId { get; set; }

    /// <summary>
    /// Название альбома.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Дата выхода.
    /// </summary>
    public DateTime ReleaseDate { get; set; }

    /// <summary>
    /// Цена альбома.
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Лимитированное ли издание.
    /// </summary>
    public bool IsLimitedEdition { get; set; }
}
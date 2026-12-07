using Practice.DataAccess.Models;

namespace Practice.DataAccess.Repositories;

/// <summary>
/// Операции CRUD над альбомами.
/// </summary>
public interface IAlbumRepository
{
    /// <summary>
    /// Создаёт альбом и возвращает его идентификатор.
    /// </summary>
    /// <param name="album">Новый альбом.</param>
    /// <returns>Идентификатор созданной записи.</returns>
    Task<Guid> CreateAsync(Album album);

    /// <summary>
    /// Возвращает альбом по идентификатору или null.
    /// </summary>
    /// <param name="albumId">Идентификатор альбома.</param>
    /// <returns>Альбом или null, если записи нет.</returns>
    Task<Album?> GetByIdAsync(Guid albumId);

    /// <summary>
    /// Возвращает все альбомы.
    /// </summary>
    /// <returns>Список альбомов.</returns>
    Task<IReadOnlyList<Album>> GetAllAsync();

    /// <summary>
    /// Обновляет альбом.
    /// </summary>
    /// <param name="album">Альбом с новыми значениями.</param>
    /// <returns>True, если запись найдена и обновлена.</returns>
    Task<bool> UpdateAsync(Album album);

    /// <summary>
    /// Удаляет альбом.
    /// </summary>
    /// <param name="albumId">Идентификатор альбома.</param>
    /// <returns>True, если запись найдена и удалена.</returns>
    Task<bool> DeleteAsync(Guid albumId);
}
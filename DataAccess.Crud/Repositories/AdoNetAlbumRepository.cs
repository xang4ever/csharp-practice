using System.Data;
using Microsoft.Data.SqlClient;
using Practice.DataAccess.Models;

namespace Practice.DataAccess.Repositories;

/// <summary>
/// Реализация CRUD для альбомов через ADO.NET.
/// </summary>
public sealed class AdoNetAlbumRepository : IAlbumRepository
{
    private readonly string _connectionString;

    /// <summary>
    /// Создаёт репозиторий.
    /// </summary>
    /// <param name="connectionString">Строка подключения.</param>
    public AdoNetAlbumRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    /// <inheritdoc />
    public async Task<Guid> CreateAsync(Album album)
    {
        // GUID создаёт сама база (DEFAULT NEWID()), мы получаем его через OUTPUT.
        const string sql = """
			INSERT INTO dbo.Albums (ArtistId, Title, ReleaseDate, Price, IsLimitedEdition)
			OUTPUT INSERTED.AlbumId
			VALUES (@ArtistId, @Title, @ReleaseDate, @Price, @IsLimitedEdition);
			""";

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        AddAlbumParameters(command, album);

        await connection.OpenAsync();
        var newId = await command.ExecuteScalarAsync();

        return (Guid)newId!;
    }

    /// <inheritdoc />
    public async Task<Album?> GetByIdAsync(Guid albumId)
    {
        const string sql = """
			SELECT AlbumId, ArtistId, Title, ReleaseDate, Price, IsLimitedEdition
			FROM dbo.Albums
			WHERE AlbumId = @AlbumId;
			""";

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@AlbumId", SqlDbType.UniqueIdentifier).Value = albumId;

        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        return await reader.ReadAsync() ? ReadAlbum(reader) : null;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Album>> GetAllAsync()
    {
        const string sql = """
			SELECT AlbumId, ArtistId, Title, ReleaseDate, Price, IsLimitedEdition
			FROM dbo.Albums
			ORDER BY ReleaseDate;
			""";

        var albums = new List<Album>();

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);

        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            albums.Add(ReadAlbum(reader));
        }

        return albums;
    }

    /// <inheritdoc />
    public async Task<bool> UpdateAsync(Album album)
    {
        const string sql = """
			UPDATE dbo.Albums
			SET ArtistId = @ArtistId,
				Title = @Title,
				ReleaseDate = @ReleaseDate,
				Price = @Price,
				IsLimitedEdition = @IsLimitedEdition
			WHERE AlbumId = @AlbumId;
			""";

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        AddAlbumParameters(command, album);
        command.Parameters.Add("@AlbumId", SqlDbType.UniqueIdentifier).Value = album.AlbumId;

        await connection.OpenAsync();
        var affectedRows = await command.ExecuteNonQueryAsync();

        return affectedRows > 0;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(Guid albumId)
    {
        const string sql = "DELETE FROM dbo.Albums WHERE AlbumId = @AlbumId;";

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@AlbumId", SqlDbType.UniqueIdentifier).Value = albumId;

        await connection.OpenAsync();
        var affectedRows = await command.ExecuteNonQueryAsync();

        return affectedRows > 0;
    }

    // Значения передаются только параметрами, это защищает от SQL-инъекций.
    private static void AddAlbumParameters(SqlCommand command, Album album)
    {
        command.Parameters.Add("@ArtistId", SqlDbType.Int).Value = album.ArtistId;
        command.Parameters.Add("@Title", SqlDbType.NVarChar, 150).Value = album.Title;
        command.Parameters.Add("@ReleaseDate", SqlDbType.Date).Value = album.ReleaseDate;

        // Для DECIMAL(8, 2) явно задаём точность и масштаб, как в таблице.
        var priceParameter = command.Parameters.Add("@Price", SqlDbType.Decimal);
        priceParameter.Precision = 8;
        priceParameter.Scale = 2;
        priceParameter.Value = album.Price;

        command.Parameters.Add("@IsLimitedEdition", SqlDbType.Bit).Value = album.IsLimitedEdition;
    }

    // Порядок колонок совпадает с порядком в SELECT.
    private static Album ReadAlbum(SqlDataReader reader)
    {
        return new Album
        {
            AlbumId = reader.GetGuid(0),
            ArtistId = reader.GetInt32(1),
            Title = reader.GetString(2),
            ReleaseDate = reader.GetDateTime(3),
            Price = reader.GetDecimal(4),
            IsLimitedEdition = reader.GetBoolean(5)
        };
    }
}
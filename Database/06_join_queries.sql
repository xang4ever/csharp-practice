-- Выборки из нескольких связанных таблиц.
USE MusicLibrary;
GO

-- 1. INNER JOIN: полный состав плейлистов (только пересечение, 29 строк).
SELECT p.Title AS Playlist, l.DisplayName AS Owner, ar.ArtistName, t.Title AS Track, pt.Position
FROM dbo.PlaylistTracks AS pt
INNER JOIN dbo.Playlists AS p ON p.PlaylistId = pt.PlaylistId
INNER JOIN dbo.Listeners AS l ON l.ListenerId = p.ListenerId
INNER JOIN dbo.Tracks AS t ON t.TrackId = pt.TrackId
INNER JOIN dbo.Albums AS al ON al.AlbumId = t.AlbumId
INNER JOIN dbo.Artists AS ar ON ar.ArtistId = al.ArtistId
ORDER BY l.DisplayName, p.Title, pt.Position;

-- 2. LEFT JOIN: все слушатели и число их плейлистов, в том числе у кого их нет.
SELECT l.DisplayName, COUNT(p.PlaylistId) AS PlaylistsCount
FROM dbo.Listeners AS l
LEFT JOIN dbo.Playlists AS p ON p.ListenerId = l.ListenerId
GROUP BY l.ListenerId, l.DisplayName
ORDER BY PlaylistsCount DESC, l.DisplayName;

-- 3. RIGHT JOIN: все жанры, даже если треков в жанре нет.
SELECT g.GenreName, t.Title
FROM dbo.Tracks AS t
RIGHT JOIN dbo.Genres AS g ON g.GenreId = t.GenreId
ORDER BY g.GenreId, t.Title;

-- 4. LEFT JOIN с IS NULL: треки, которых нет ни в одном плейлисте.
SELECT t.Title
FROM dbo.Tracks AS t
LEFT JOIN dbo.PlaylistTracks AS pt ON pt.TrackId = t.TrackId
WHERE pt.PlaylistId IS NULL;

-- 5. INTERSECT (пересечение множеств): треки, которые есть и в «mastered ты прикинь», и в «не полиглотическая музыка».
SELECT t.Title
FROM dbo.Tracks AS t
INNER JOIN dbo.PlaylistTracks AS pt ON pt.TrackId = t.TrackId
INNER JOIN dbo.Playlists AS p ON p.PlaylistId = pt.PlaylistId
WHERE p.Title = N'mastered ты прикинь'
INTERSECT
SELECT t.Title
FROM dbo.Tracks AS t
INNER JOIN dbo.PlaylistTracks AS pt ON pt.TrackId = t.TrackId
INNER JOIN dbo.Playlists AS p ON p.PlaylistId = pt.PlaylistId
WHERE p.Title = N'не полиглотическая музыка'
ORDER BY Title;

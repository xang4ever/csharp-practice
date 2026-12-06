-- Выборки с группировкой.
USE MusicLibrary;
GO

-- 1. Число треков и средняя длительность по жанрам, включая жанр без треков.
SELECT g.GenreName,
	COUNT(t.TrackId) AS TracksCount,
	CAST(AVG(CAST(t.DurationSeconds AS DECIMAL(10, 2))) AS DECIMAL(10, 2)) AS AvgSeconds
FROM dbo.Genres AS g
LEFT JOIN dbo.Tracks AS t ON t.GenreId = g.GenreId
GROUP BY g.GenreId, g.GenreName
ORDER BY TracksCount DESC, g.GenreName;

-- 2. Треки, которые встречаются минимум в двух плейлистах.
SELECT t.Title, COUNT(*) AS InPlaylists
FROM dbo.Tracks AS t
INNER JOIN dbo.PlaylistTracks AS pt ON pt.TrackId = t.TrackId
GROUP BY t.TrackId, t.Title
HAVING COUNT(*) >= 2
ORDER BY InPlaylists DESC, t.Title;

-- 3. Число альбомов и средняя цена по исполнителям, включая исполнителя без альбомов.
SELECT ar.ArtistName,
	COUNT(al.AlbumId) AS AlbumsCount,
	CAST(AVG(al.Price) AS DECIMAL(10, 2)) AS AvgPrice
FROM dbo.Artists AS ar
LEFT JOIN dbo.Albums AS al ON al.ArtistId = ar.ArtistId
GROUP BY ar.ArtistId, ar.ArtistName
ORDER BY ar.ArtistName;

-- 4. Альбомы, в которых три и больше трека, и их общая длительность в секундах.
SELECT al.Title, COUNT(*) AS TracksCount, SUM(t.DurationSeconds) AS TotalSeconds
FROM dbo.Tracks AS t
INNER JOIN dbo.Albums AS al ON al.AlbumId = t.AlbumId
GROUP BY al.AlbumId, al.Title
HAVING COUNT(*) >= 3
ORDER BY TotalSeconds DESC;

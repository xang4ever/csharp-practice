-- Изменение и удаление данных. Всё в транзакции с откатом, чтобы данные остались прежними.
USE MusicLibrary;
GO

BEGIN TRANSACTION;

-- 1. Повысить на 15 процентов цену обычных альбомов, вышедших до 2021 года (3 строки).
UPDATE dbo.Albums
SET Price = ROUND(Price * 1.15, 2)
WHERE IsLimitedEdition = 0 AND ReleaseDate < '20210101';

-- 2. Сделать приватными плейлисты слушателей без Premium (3 строки).
UPDATE p
SET p.IsPublic = 0
FROM dbo.Playlists AS p
INNER JOIN dbo.Listeners AS l ON l.ListenerId = p.ListenerId
WHERE l.IsPremium = 0;

-- 3. Удалить приватные плейлисты вместе с их составом.
-- Сначала дочерние строки, иначе внешний ключ не даст удалить плейлист.
DELETE FROM dbo.PlaylistTracks
WHERE PlaylistId IN (SELECT PlaylistId FROM dbo.Playlists WHERE IsPublic = 0);

DELETE FROM dbo.Playlists
WHERE IsPublic = 0;

-- 4. Проверка результата внутри транзакции.
SELECT Title, Price FROM dbo.Albums WHERE ReleaseDate < '20210101' ORDER BY ReleaseDate;
SELECT COUNT(*) AS PlaylistsLeft FROM dbo.Playlists;
SELECT COUNT(*) AS PlaylistTracksLeft FROM dbo.PlaylistTracks;

-- Откат. Чтобы сохранить изменения, замените на COMMIT TRANSACTION.
ROLLBACK TRANSACTION;

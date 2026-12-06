-- Выборка с фильтрацией и сортировкой.
USE MusicLibrary;
GO

-- 1. Треки длиннее 150 секунд, от самых длинных.
SELECT Title, DurationSeconds
FROM dbo.Tracks
WHERE DurationSeconds > 150
ORDER BY DurationSeconds DESC, Title;

-- 2. Обычные (не лимитированные) альбомы не дороже 3500, по дате выхода.
SELECT Title, ReleaseDate, Price
FROM dbo.Albums
WHERE IsLimitedEdition = 0 AND Price <= 3500
ORDER BY ReleaseDate ASC;

-- 3. Треки с пометкой Explicit по алфавиту.
SELECT Title, DurationSeconds
FROM dbo.Tracks
WHERE IsExplicit = 1
ORDER BY Title;

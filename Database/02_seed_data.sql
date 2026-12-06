-- Тестовые данные музыкальной библиотеки. Длительности треков приблизительные.
USE MusicLibrary;
GO

INSERT INTO dbo.Genres (GenreName)
VALUES (N'Sigilkore'), (N'shryne'), (N'Рэп и Хип-хоп'), (N'drain'), (N'Джаз'), (N'Эмбиент');

INSERT INTO dbo.Artists (ArtistName, Country)
VALUES
	(N'@showmyfangz', N'США'),
	(N'w1tchlxrd', N'Египет'),
	(N'ONDA ANDAR', N'Россия'),
	(N'Bladee', N'Швеция'),
	(N'universe', N'США'),
	(N'Yung Lean', N'Швеция');

INSERT INTO dbo.Albums (ArtistId, Title, ReleaseDate, Price, IsLimitedEdition)
VALUES
	(1, N'{{166}} 𝖓𝖔𝕶𝖙𝖎𝖋𝖊𝖗𝖘 𝖘𝖞𝖒𝖕𝖍𝖔𝖓𝖞 {{166}}', '2020-11-17', 9999.00, 0),
	(1, N'PRYNXE OF THE NIGHT', '2019-10-31', 1063.00, 0),
	(2, N'SHRYNE WORLD', '2022-12-13', 3342.00, 0),
	(2, N'- crossroad cuts -', '2026-03-14', 1590.00, 0),
	(3, N'one way ticket', '2026-09-18', 2590.00, 0),
	(3, N'KIDSCRY2DAY', '2026-02-13', 6640.00, 1),
	(4, N'ICEDANCER', '2018-12-29', 9990.00, 0),
	(5, N'Windows XP', '2024-06-23', 2590.00, 1),
	(5, N'Sonic Exe Lullabies', '2022-08-30', 5990.00, 0);

-- Треки: альбом определяется по названию, порядок вставки задаёт SortOrder.
INSERT INTO dbo.Tracks (AlbumId, GenreId, Title, DurationSeconds, IsExplicit)
SELECT a.AlbumId, v.GenreId, v.Title, v.DurationSeconds, v.IsExplicit
FROM (VALUES
	(1, N'{{166}} 𝖓𝖔𝕶𝖙𝖎𝖋𝖊𝖗𝖘 𝖘𝖞𝖒𝖕𝖍𝖔𝖓𝖞 {{166}}', 1, N'BodyPartz', 79, 0),
	(2, N'{{166}} 𝖓𝖔𝕶𝖙𝖎𝖋𝖊𝖗𝖘 𝖘𝖞𝖒𝖕𝖍𝖔𝖓𝖞 {{166}}', 1, N'𝔞𝔵𝔵 ~ 𝖆𝖑𝖑 𝖊𝖞𝖊𝖟 𝖔𝖓 𝖒𝖊 [@1006x3]🕷🕸', 84, 0),
	(3, N'{{166}} 𝖓𝖔𝕶𝖙𝖎𝖋𝖊𝖗𝖘 𝖘𝖞𝖒𝖕𝖍𝖔𝖓𝖞 {{166}}', 1, N'𝖇𝖚𝖗𝖓 𝖎𝖓 𝖒𝖞 𝖑𝖎𝖌𝖍𝖙 #xxet ⭐️💫☀️.mp166', 129, 0),
	(4, N'{{166}} 𝖓𝖔𝕶𝖙𝖎𝖋𝖊𝖗𝖘 𝖘𝖞𝖒𝖕𝖍𝖔𝖓𝖞 {{166}}', 1, N'𝖆𝖑𝖑 𝖎 𝖘𝖊𝖊 [GAWD]', 100, 0),
	(5, N'PRYNXE OF THE NIGHT', 1, N'RED XXABBATH', 109, 0),
	(6, N'PRYNXE OF THE NIGHT', 1, N'BLAXXPHEMY #FUXKINONMARY', 138, 0),
	(7, N'SHRYNE WORLD', 2, N'H1dd3n Deity', 148, 0),
	(8, N'SHRYNE WORLD', 2, N'3M3R42D T4BL3TS', 145, 0),
	(9, N'SHRYNE WORLD', 2, N'Gods Come From Pain', 82, 0),
	(10, N'- crossroad cuts -', 2, N'web of desire', 168, 0),
	(11, N'- crossroad cuts -', 2, N'fall from eden', 159, 0),
	(12, N'KIDSCRY2DAY', 3, N'sleep mode', 173, 0),
	(13, N'KIDSCRY2DAY', 3, N'XS', 130, 0),
	(14, N'KIDSCRY2DAY', 3, N'online pirate station XD', 122, 0),
	(15, N'one way ticket', 3, N'one way ticket', 140, 0),
	(16, N'one way ticket', 3, N'badger', 193, 0),
	(17, N'ICEDANCER', 4, N'BE NICE TO ME', 127, 0),
	(18, N'ICEDANCER', 4, N'SIDE BY SIDE', 136, 0),
	(19, N'ICEDANCER', 4, N'ANYTHING', 157, 0),
	(20, N'Windows XP', 5, N'Astronomic', 183, 1),
	(21, N'Windows XP', 5, N'Misbehavior', 128, 1),
	(22, N'Sonic Exe Lullabies', 5, N'Backlash.exe', 131, 1),
	(23, N'Sonic Exe Lullabies', 5, N'Mask.exe', 121, 1)
) AS v (SortOrder, AlbumTitle, GenreId, Title, DurationSeconds, IsExplicit)
INNER JOIN dbo.Albums AS a ON a.Title = v.AlbumTitle
ORDER BY v.SortOrder;

INSERT INTO dbo.Listeners (DisplayName, Email, IsPremium, RegisteredAt)
VALUES
	(N'17stab', N'17stab@example.com', 1, '2022-09-01T12:00:00'),
	(N'spycatcher tess', N'spycatcher@example.com', 1, '2024-10-14T18:20:00'),
	(N'Xenna 🦄👁', N'xenna@example.com', 0, '2021-01-09T09:30:00'),
	(N'нет я не полиглот', N'polyglot@example.com', 0, '2024-03-22T20:45:00'),
	(N'типичный пажык', N'pazhyk@example.com', 0, '2024-06-05T14:10:00'),
	(N'𝙥 𝙨 𝙮 𝙜 𝙡 𝙞 𝙩 𝙯', N'psyglitz@example.com', 0, '2019-09-18T11:00:00');

INSERT INTO dbo.Playlists (ListenerId, Title, CreatedAt, IsPublic)
VALUES
	(1, N'⛧', '2025-09-05T10:00:00', 1),
	(1, N'hope', '2025-11-20T08:30:00', 1),
	(2, N'mastered ты прикинь', '2025-10-20T19:00:00', 1),
	(3, N'чоткая музыка в прияяяру', '2026-02-01T21:15:00', 1),
	(4, N'не полиглотическая музыка', '2026-04-02T23:00:00', 0),
	(5, N'типичная пажыская музыка', '2026-06-20T17:45:00', 1);

-- Состав плейлистов: плейлист и трек определяются по названию.
INSERT INTO dbo.PlaylistTracks (PlaylistId, TrackId, Position, AddedAt)
SELECT p.PlaylistId, t.TrackId, v.Position, DATEADD(DAY, v.Position, p.CreatedAt)
FROM (VALUES
	(N'⛧', N'BE NICE TO ME', 1),
	(N'⛧', N'SIDE BY SIDE', 2),
	(N'⛧', N'Backlash.exe', 3),
	(N'⛧', N'𝖆𝖑𝖑 𝖎 𝖘𝖊𝖊 [GAWD]', 4),
	(N'hope', N'H1dd3n Deity', 1),
	(N'hope', N'one way ticket', 2),
	(N'hope', N'Astronomic', 3),
	(N'hope', N'Mask.exe', 4),
	(N'mastered ты прикинь', N'BodyPartz', 1),
	(N'mastered ты прикинь', N'𝔞𝔵𝔵 ~ 𝖆𝖑𝖑 𝖊𝖞𝖊𝖟 𝖔𝖓 𝖒𝖊 [@1006x3]🕷🕸', 2),
	(N'mastered ты прикинь', N'𝖇𝖚𝖗𝖓 𝖎𝖓 𝖒𝖞 𝖑𝖎𝖌𝖍𝖙 #xxet ⭐️💫☀️.mp166', 3),
	(N'mastered ты прикинь', N'𝖆𝖑𝖑 𝖎 𝖘𝖊𝖊 [GAWD]', 4),
	(N'mastered ты прикинь', N'RED XXABBATH', 5),
	(N'mastered ты прикинь', N'BLAXXPHEMY #FUXKINONMARY', 6),
	(N'чоткая музыка в прияяяру', N'sleep mode', 1),
	(N'чоткая музыка в прияяяру', N'3M3R42D T4BL3TS', 2),
	(N'чоткая музыка в прияяяру', N'badger', 3),
	(N'чоткая музыка в прияяяру', N'ANYTHING', 4),
	(N'чоткая музыка в прияяяру', N'Astronomic', 5),
	(N'чоткая музыка в прияяяру', N'online pirate station XD', 6),
	(N'не полиглотическая музыка', N'Gods Come From Pain', 1),
	(N'не полиглотическая музыка', N'web of desire', 2),
	(N'не полиглотическая музыка', N'ANYTHING', 3),
	(N'не полиглотическая музыка', N'RED XXABBATH', 4),
	(N'не полиглотическая музыка', N'BodyPartz', 5),
	(N'типичная пажыская музыка', N'3M3R42D T4BL3TS', 1),
	(N'типичная пажыская музыка', N'𝔞𝔵𝔵 ~ 𝖆𝖑𝖑 𝖊𝖞𝖊𝖟 𝖔𝖓 𝖒𝖊 [@1006x3]🕷🕸', 2),
	(N'типичная пажыская музыка', N'XS', 3),
	(N'типичная пажыская музыка', N'fall from eden', 4)
) AS v (PlaylistTitle, TrackTitle, Position)
INNER JOIN dbo.Playlists AS p ON p.Title = v.PlaylistTitle
INNER JOIN dbo.Tracks AS t ON t.Title = v.TrackTitle;
GO
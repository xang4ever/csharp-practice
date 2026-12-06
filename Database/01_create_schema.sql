-- Создание базы данных и таблиц музыкальной библиотеки.
IF DB_ID(N'MusicLibrary') IS NULL
	CREATE DATABASE MusicLibrary;
GO

USE MusicLibrary;
GO

-- Жанры (связь 1:N с треками).
CREATE TABLE dbo.Genres
(
	GenreId INT IDENTITY(1, 1) NOT NULL,
	GenreName NVARCHAR(50) NOT NULL,
	CONSTRAINT PK_Genres PRIMARY KEY (GenreId)
);

-- Исполнители (связь 1:N с альбомами).
CREATE TABLE dbo.Artists
(
	ArtistId INT IDENTITY(1, 1) NOT NULL,
	ArtistName NVARCHAR(100) NOT NULL,
	Country NVARCHAR(50) NOT NULL,
	CONSTRAINT PK_Artists PRIMARY KEY (ArtistId)
);

-- Альбомы (связь 1:N с треками).
CREATE TABLE dbo.Albums
(
	AlbumId UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_Albums_AlbumId DEFAULT NEWID(),
	ArtistId INT NOT NULL,
	Title NVARCHAR(150) NOT NULL,
	ReleaseDate DATE NOT NULL,
	Price DECIMAL(8, 2) NOT NULL,
	IsLimitedEdition BIT NOT NULL CONSTRAINT DF_Albums_IsLimitedEdition DEFAULT 0,
	CONSTRAINT PK_Albums PRIMARY KEY (AlbumId),
	CONSTRAINT FK_Albums_Artists FOREIGN KEY (ArtistId) REFERENCES dbo.Artists (ArtistId),
	CONSTRAINT CK_Albums_Price CHECK (Price >= 0)
);

-- Треки.
CREATE TABLE dbo.Tracks
(
	TrackId INT IDENTITY(1, 1) NOT NULL,
	AlbumId UNIQUEIDENTIFIER NOT NULL,
	GenreId INT NOT NULL,
	Title NVARCHAR(150) NOT NULL,
	DurationSeconds INT NOT NULL,
	IsExplicit BIT NOT NULL CONSTRAINT DF_Tracks_IsExplicit DEFAULT 0,
	CONSTRAINT PK_Tracks PRIMARY KEY (TrackId),
	CONSTRAINT FK_Tracks_Albums FOREIGN KEY (AlbumId) REFERENCES dbo.Albums (AlbumId),
	CONSTRAINT FK_Tracks_Genres FOREIGN KEY (GenreId) REFERENCES dbo.Genres (GenreId),
	CONSTRAINT CK_Tracks_Duration CHECK (DurationSeconds > 0)
);

-- Слушатели (связь 1:N с плейлистами).
CREATE TABLE dbo.Listeners
(
	ListenerId INT IDENTITY(1, 1) NOT NULL,
	DisplayName NVARCHAR(100) NOT NULL,
	Email NVARCHAR(150) NOT NULL,
	IsPremium BIT NOT NULL CONSTRAINT DF_Listeners_IsPremium DEFAULT 0,
	RegisteredAt DATETIME2(0) NOT NULL CONSTRAINT DF_Listeners_RegisteredAt DEFAULT SYSDATETIME(),
	CONSTRAINT PK_Listeners PRIMARY KEY (ListenerId)
);

-- Уникальный индекс: два слушателя не могут иметь одинаковый email.
CREATE UNIQUE INDEX UX_Listeners_Email ON dbo.Listeners (Email);

-- Плейлисты.
CREATE TABLE dbo.Playlists
(
	PlaylistId UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_Playlists_PlaylistId DEFAULT NEWID(),
	ListenerId INT NOT NULL,
	Title NVARCHAR(100) NOT NULL,
	CreatedAt DATETIME2(0) NOT NULL CONSTRAINT DF_Playlists_CreatedAt DEFAULT SYSDATETIME(),
	IsPublic BIT NOT NULL CONSTRAINT DF_Playlists_IsPublic DEFAULT 1,
	CONSTRAINT PK_Playlists PRIMARY KEY (PlaylistId),
	CONSTRAINT FK_Playlists_Listeners FOREIGN KEY (ListenerId) REFERENCES dbo.Listeners (ListenerId)
);

-- Состав плейлистов: промежуточная таблица для связи N:N между плейлистами и треками.
CREATE TABLE dbo.PlaylistTracks
(
	PlaylistId UNIQUEIDENTIFIER NOT NULL,
	TrackId INT NOT NULL,
	Position INT NOT NULL,
	AddedAt DATETIME2(0) NOT NULL CONSTRAINT DF_PlaylistTracks_AddedAt DEFAULT SYSDATETIME(),
	CONSTRAINT PK_PlaylistTracks PRIMARY KEY (PlaylistId, TrackId),
	CONSTRAINT FK_PlaylistTracks_Playlists FOREIGN KEY (PlaylistId) REFERENCES dbo.Playlists (PlaylistId),
	CONSTRAINT FK_PlaylistTracks_Tracks FOREIGN KEY (TrackId) REFERENCES dbo.Tracks (TrackId),
	CONSTRAINT CK_PlaylistTracks_Position CHECK (Position > 0)
);
GO

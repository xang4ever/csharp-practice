-- Резервная копия, проверка и восстановление в новую базу.
-- Папка C:\Backups должна существовать.
BACKUP DATABASE MusicLibrary
TO DISK = N'C:\Backups\MusicLibrary.bak'
WITH INIT, NAME = N'MusicLibrary full backup', STATS = 10;
GO

RESTORE VERIFYONLY FROM DISK = N'C:\Backups\MusicLibrary.bak';
GO

-- Логические имена файлов (по умолчанию MusicLibrary и MusicLibrary_log).
RESTORE FILELISTONLY FROM DISK = N'C:\Backups\MusicLibrary.bak';
GO

RESTORE DATABASE MusicLibrary_Restored
FROM DISK = N'C:\Backups\MusicLibrary.bak'
WITH MOVE N'MusicLibrary' TO N'C:\Backups\MusicLibrary_Restored.mdf',
	MOVE N'MusicLibrary_log' TO N'C:\Backups\MusicLibrary_Restored.ldf',
	STATS = 10;
GO

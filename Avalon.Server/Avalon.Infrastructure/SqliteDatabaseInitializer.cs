using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.Sqlite;

namespace Avalon.Infrastructure
{
    public static class SqliteDatabaseInitializer
    {
        public static async Task InitializeAsync(string connectionString)
        {
            await using var connection = new SqliteConnection(connectionString);
            await connection.OpenAsync();

            await using var cmd = connection.CreateCommand();
            cmd.CommandText = """
            PRAGMA journal_mode = WAL;
            PRAGMA synchronous = NORMAL;
            PRAGMA temp_store = MEMORY;
            PRAGMA foreign_keys = ON;

            CREATE TABLE IF NOT EXISTS Accounts (
                AccountId    INTEGER PRIMARY KEY AUTOINCREMENT,
                Username     TEXT NOT NULL COLLATE NOCASE UNIQUE,
                PasswordHash TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS Characters (
                CharacterId INTEGER PRIMARY KEY AUTOINCREMENT,
                AccountId   INTEGER NOT NULL,
                SlotNumber  INTEGER NOT NULL,
                Name        TEXT NOT NULL COLLATE NOCASE UNIQUE,
                BodyType    INTEGER NOT NULL,
                Hairstyle   INTEGER NOT NULL,
                HairColor   INTEGER NOT NULL,
                Level       INTEGER NOT NULL DEFAULT 1,
                Job         INTEGER NOT NULL DEFAULT 0,
                Map         TEXT NOT NULL DEFAULT 'Tutorial',
                UNIQUE(AccountId, SlotNumber),
                FOREIGN KEY (AccountId) REFERENCES Accounts(AccountId) ON DELETE CASCADE
            );

            CREATE INDEX IF NOT EXISTS IX_Characters_AccountId ON Characters(AccountId);

            INSERT OR IGNORE INTO Accounts (AccountId, Username, PasswordHash)
            VALUES (2000001, 'arthur', '1234');
            """;

            await cmd.ExecuteNonQueryAsync();
        }
    }
}

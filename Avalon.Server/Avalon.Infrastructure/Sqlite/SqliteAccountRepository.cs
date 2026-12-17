using Avalon.Shared.Models;
using Avalon.Shared.Repositories;
using Microsoft.Data.Sqlite;

namespace Avalon.Infrastructure.Sqlite
{
    public class SqliteAccountRepository : IAccountRepository
    {
        private readonly string _connectionString;

        public SqliteAccountRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<Account?> GetByIdAsync(uint accountId)
        {
            await using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();

            await using var cmd = conn.CreateCommand();
            cmd.CommandText = """
            SELECT AccountId, Username, PasswordHash
            FROM Accounts
            WHERE AccountId = @AccountId;
            """;
            cmd.Parameters.AddWithValue("@AccountId", accountId);

            await using var reader = await cmd.ExecuteReaderAsync();
            if (!await reader.ReadAsync()) return null;

            return new Account
            {
                Id = (uint)reader.GetInt64(0),
                Username = reader.GetString(1),
                PasswordHash = reader.GetString(2)
            };
        }

        public async Task<Account?> GetByUsernameAsync(string username)
        {
            await using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();

            await using var cmd = conn.CreateCommand();
            cmd.CommandText = """
            SELECT AccountId, Username, PasswordHash
            FROM Accounts
            WHERE Username = @Username;
            """;
            cmd.Parameters.AddWithValue("@Username", username);

            await using var reader = await cmd.ExecuteReaderAsync();
            if (!await reader.ReadAsync()) return null;

            return new Account
            {
                Id = (uint)reader.GetInt64(0),
                Username = reader.GetString(1),
                PasswordHash = reader.GetString(2)
            };
        }

        public async Task<Account> SaveAccountAsync(Account account)
        {
            await using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();

            await using var cmd = conn.CreateCommand();

            if (account.Id == 0)
            {
                cmd.CommandText = """
                INSERT INTO Accounts (Username, PasswordHash)
                VALUES (@Username, @PasswordHash)
                RETURNING AccountId;
                """;
                cmd.Parameters.AddWithValue("@Username", account.Username);
                cmd.Parameters.AddWithValue("@PasswordHash", account.PasswordHash);

                var newId = await cmd.ExecuteScalarAsync();
                account.Id = Convert.ToUInt32(newId);
            }
            else
            {
                cmd.CommandText = """
                UPDATE Accounts
                SET Username = @Username,
                    PasswordHash = @PasswordHash
                WHERE AccountId = @AccountId;
                """;
                cmd.Parameters.AddWithValue("@AccountId", account.Id);
                cmd.Parameters.AddWithValue("@Username", account.Username);
                cmd.Parameters.AddWithValue("@PasswordHash", account.PasswordHash);

                await cmd.ExecuteNonQueryAsync();
            }

            return account;
        }

        public async Task<bool> DeleteAccountAsync(uint accountId)
        {
            await using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();

            await using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Accounts WHERE AccountId = @AccountId;";
            cmd.Parameters.AddWithValue("@AccountId", accountId);

            return await cmd.ExecuteNonQueryAsync() > 0;
        }
    }
}
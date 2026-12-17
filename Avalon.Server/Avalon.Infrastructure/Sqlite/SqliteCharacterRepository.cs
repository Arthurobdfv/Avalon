using Avalon.Shared.Models;
using Avalon.Shared.Repositories;
using Microsoft.Data.Sqlite;

namespace Avalon.Infrastructure.Repositories;

public class SqliteCharacterRepository : ICharacterRepository
{
    private readonly string _connectionString;

    public SqliteCharacterRepository(string dbPath = "Data/avalon.db")
    {
        var directory = Path.GetDirectoryName(dbPath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        // Pooling is enabled by default in Microsoft.Data.Sqlite
        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = dbPath,
            Mode = SqliteOpenMode.ReadWriteCreate,
            Cache = SqliteCacheMode.Shared
        }.ToString();
    }

    public string ConnectionString => _connectionString;

    public async Task<List<Character>> GetCharactersAsync()
    {
        await using var conn = new SqliteConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT CharacterId, AccountId, SlotNumber, Name, BodyType, Hairstyle, HairColor, Level, Job, Map
            FROM Characters;
            """;

        return await ReadCharactersAsync(cmd);
    }

    public async Task<List<Character>> GetAccountCharactersAsync(uint accountId)
    {
        await using var conn = new SqliteConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT CharacterId, AccountId, SlotNumber, Name, BodyType, Hairstyle, HairColor, Level, Job, Map
            FROM Characters
            WHERE AccountId = @AccountId
            ORDER BY SlotNumber ASC;
            """;
        cmd.Parameters.AddWithValue("@AccountId", accountId);

        return await ReadCharactersAsync(cmd);
    }

    public async Task<bool> IsNameTakenAsync(string name)
    {
        await using var conn = new SqliteConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT 1 FROM Characters WHERE Name = @Name LIMIT 1;";
        cmd.Parameters.AddWithValue("@Name", name);

        var result = await cmd.ExecuteScalarAsync();
        return result is not null;
    }

    public async Task<Character> SaveCharacterAsync(Character character)
    {
        await using var conn = new SqliteConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();

        if (character.CharacterId == 0)
        {
            cmd.CommandText = """
                INSERT INTO Characters (AccountId, SlotNumber, Name, BodyType, Hairstyle, HairColor, Level, Job, Map)
                VALUES (@AccountId, @SlotNumber, @Name, @BodyType, @Hairstyle, @HairColor, @Level, @Job, @Map)
                RETURNING CharacterId;
                """;
            BindParameters(cmd, character);

            var newId = await cmd.ExecuteScalarAsync();
            character.CharacterId = Convert.ToUInt32(newId);
        }
        else
        {
            cmd.CommandText = """
                UPDATE Characters
                SET AccountId = @AccountId,
                    SlotNumber = @SlotNumber,
                    Name = @Name,
                    BodyType = @BodyType,
                    Hairstyle = @Hairstyle,
                    HairColor = @HairColor,
                    Level = @Level,
                    Job = @Job,
                    Map = @Map
                WHERE CharacterId = @CharacterId;
                """;
            cmd.Parameters.AddWithValue("@CharacterId", character.CharacterId);
            BindParameters(cmd, character);

            await cmd.ExecuteNonQueryAsync();
        }

        return character;
    }

    public async Task<bool> DeleteCharacterAsync(uint characterId)
    {
        await using var conn = new SqliteConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Characters WHERE CharacterId = @CharacterId;";
        cmd.Parameters.AddWithValue("@CharacterId", characterId);

        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    private static void BindParameters(SqliteCommand cmd, Character c)
    {
        cmd.Parameters.AddWithValue("@AccountId", c.AccountId);
        cmd.Parameters.AddWithValue("@SlotNumber", c.SlotNumber);
        cmd.Parameters.AddWithValue("@Name", c.Name);
        cmd.Parameters.AddWithValue("@BodyType", c.BodyType);
        cmd.Parameters.AddWithValue("@Hairstyle", c.Hairstyle);
        cmd.Parameters.AddWithValue("@HairColor", c.HairColor);
        cmd.Parameters.AddWithValue("@Level", c.BaseLevel);
        cmd.Parameters.AddWithValue("@Job", c.Job);
        cmd.Parameters.AddWithValue("@Map", c.Map);
    }

    private static async Task<List<Character>> ReadCharactersAsync(SqliteCommand cmd)
    {
        var list = new List<Character>();
        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(new Character
            {
                CharacterId = (uint)reader.GetInt64(0),
                AccountId = (uint)reader.GetInt64(1),
                SlotNumber = reader.GetByte(2),
                Name = reader.GetString(3),
                BodyType = reader.GetByte(4),
                Hairstyle = (ushort)reader.GetInt32(5),
                HairColor = (ushort)reader.GetInt32(6),
                BaseLevel = reader.GetInt32(7),
                Job = reader.GetInt32(8),
                Map = reader.GetString(9)
            });
        }

        return list;
    }
}
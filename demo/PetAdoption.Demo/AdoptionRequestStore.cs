using Microsoft.Data.Sqlite;

namespace PetAdoption.Demo;

public sealed class AdoptionRequestStore(string databasePath)
{
    private readonly string connectionString = new SqliteConnectionStringBuilder
    {
        DataSource = databasePath,
        Pooling = false
    }.ToString();

    internal async Task InitializeAsync()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(databasePath)!);
        await using var connection = new SqliteConnection(connectionString);
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS adoption_requests (
                id INTEGER PRIMARY KEY,
                listing_id INTEGER NOT NULL,
                message TEXT NOT NULL,
                created_at_utc TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
            );
            """;
        await command.ExecuteNonQueryAsync();
    }

    internal async Task<long> SaveAsync(int listingId, string message, CancellationToken cancellationToken)
    {
        await using var connection = new SqliteConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO adoption_requests (listing_id, message)
            VALUES ($listingId, $message)
            RETURNING id;
            """;
        command.Parameters.AddWithValue("$listingId", listingId);
        command.Parameters.AddWithValue("$message", message);
        return (long)(await command.ExecuteScalarAsync(cancellationToken))!;
    }
}

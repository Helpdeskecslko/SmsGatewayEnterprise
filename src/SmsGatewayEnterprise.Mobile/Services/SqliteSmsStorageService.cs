using Microsoft.Data.Sqlite;
using SmsGatewayEnterprise.Mobile.Models;

namespace SmsGatewayEnterprise.Mobile.Services;

public sealed class SqliteSmsStorageService : ISmsStorageService
{
    private readonly string _databasePath;

    public SqliteSmsStorageService()
    {
        var appDataPath = FileSystem.AppDataDirectory;
        _databasePath = Path.Combine(appDataPath, "sms_gateway_enterprise.db");
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await EnsureDatabaseAsync(cancellationToken);
    }

    public async Task SaveAsync(SmsMessageRecord record, CancellationToken cancellationToken = default)
    {
        await EnsureDatabaseAsync(cancellationToken);
        await using var connection = new SqliteConnection($"Data Source={_databasePath};Version=3;");
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.CommandText = @"
            INSERT INTO SmsMessages (Id, MessageId, Sender, Body, ReceivedAtUtc, IsUploaded, UploadAttempts, LastError, DeviceId)
            VALUES (@Id, @MessageId, @Sender, @Body, @ReceivedAtUtc, @IsUploaded, @UploadAttempts, @LastError, @DeviceId);
        ";
        command.Parameters.AddWithValue("@Id", record.Id.ToString());
        command.Parameters.AddWithValue("@MessageId", record.MessageId);
        command.Parameters.AddWithValue("@Sender", record.Sender);
        command.Parameters.AddWithValue("@Body", record.Body);
        command.Parameters.AddWithValue("@ReceivedAtUtc", record.ReceivedAtUtc.ToString("O"));
        command.Parameters.AddWithValue("@IsUploaded", record.IsUploaded);
        command.Parameters.AddWithValue("@UploadAttempts", record.UploadAttempts);
        command.Parameters.AddWithValue("@LastError", (object?)record.LastError ?? DBNull.Value);
        command.Parameters.AddWithValue("@DeviceId", record.DeviceId);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<SmsMessageRecord>> GetRecentAsync(int limit = 50, CancellationToken cancellationToken = default)
    {
        await EnsureDatabaseAsync(cancellationToken);
        await using var connection = new SqliteConnection($"Data Source={_databasePath};Version=3;");
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT Id, MessageId, Sender, Body, ReceivedAtUtc, IsUploaded, UploadAttempts, LastError, DeviceId
            FROM SmsMessages
            ORDER BY ReceivedAtUtc DESC
            LIMIT @Limit;
        ";
        command.Parameters.AddWithValue("@Limit", limit);

        var records = new List<SmsMessageRecord>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            records.Add(new SmsMessageRecord
            {
                Id = Guid.Parse(reader.GetString(0)),
                MessageId = reader.GetString(1),
                Sender = reader.GetString(2),
                Body = reader.GetString(3),
                ReceivedAtUtc = DateTime.Parse(reader.GetString(4)),
                IsUploaded = reader.GetBoolean(5),
                UploadAttempts = reader.GetInt32(6),
                LastError = reader.IsDBNull(7) ? null : reader.GetString(7),
                DeviceId = reader.GetString(8)
            });
        }

        return records;
    }

    public async Task<IReadOnlyList<SmsMessageRecord>> GetPendingAsync(CancellationToken cancellationToken = default)
    {
        await EnsureDatabaseAsync(cancellationToken);
        await using var connection = new SqliteConnection($"Data Source={_databasePath};Version=3;");
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT Id, MessageId, Sender, Body, ReceivedAtUtc, IsUploaded, UploadAttempts, LastError, DeviceId
            FROM SmsMessages
            WHERE IsUploaded = 0
            ORDER BY ReceivedAtUtc ASC;
        ";
        var records = new List<SmsMessageRecord>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            records.Add(new SmsMessageRecord
            {
                Id = Guid.Parse(reader.GetString(0)),
                MessageId = reader.GetString(1),
                Sender = reader.GetString(2),
                Body = reader.GetString(3),
                ReceivedAtUtc = DateTime.Parse(reader.GetString(4)),
                IsUploaded = reader.GetBoolean(5),
                UploadAttempts = reader.GetInt32(6),
                LastError = reader.IsDBNull(7) ? null : reader.GetString(7),
                DeviceId = reader.GetString(8)
            });
        }

        return records;
    }

    public async Task UpdateUploadResultAsync(SmsMessageRecord record, bool success, string? error, CancellationToken cancellationToken = default)
    {
        await EnsureDatabaseAsync(cancellationToken);
        await using var connection = new SqliteConnection($"Data Source={_databasePath};Version=3;");
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.CommandText = @"
            UPDATE SmsMessages
            SET IsUploaded = @IsUploaded,
                UploadAttempts = @UploadAttempts,
                LastError = @LastError
            WHERE Id = @Id;
        ";
        command.Parameters.AddWithValue("@Id", record.Id.ToString());
        command.Parameters.AddWithValue("@IsUploaded", success);
        command.Parameters.AddWithValue("@UploadAttempts", record.UploadAttempts);
        command.Parameters.AddWithValue("@LastError", (object?)error ?? DBNull.Value);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private async Task EnsureDatabaseAsync(CancellationToken cancellationToken)
    {
        if (File.Exists(_databasePath))
        {
            return;
        }

        await using var connection = new SqliteConnection($"Data Source={_databasePath};Version=3;");
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = @"
            CREATE TABLE IF NOT EXISTS SmsMessages (
                Id TEXT PRIMARY KEY,
                MessageId TEXT NOT NULL,
                Sender TEXT NOT NULL,
                Body TEXT NOT NULL,
                ReceivedAtUtc TEXT NOT NULL,
                IsUploaded INTEGER NOT NULL,
                UploadAttempts INTEGER NOT NULL,
                LastError TEXT,
                DeviceId TEXT NOT NULL
            );
        ";
        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}

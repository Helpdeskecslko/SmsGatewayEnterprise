using Microsoft.Data.Sqlite;
using SmsGatewayEnterprise.Api.Models;

namespace SmsGatewayEnterprise.Api.Services;

public sealed class SqliteSmsRepository : ISmsRepository
{
    private readonly string _databasePath;

    public SqliteSmsRepository(IHostEnvironment environment)
    {
        _databasePath = Path.Combine(environment.ContentRootPath, "App_Data", "sms_gateway_enterprise.db");
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_databasePath)!);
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
                DeviceId TEXT NOT NULL
            );
        ";
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task SaveAsync(SmsInboundMessage message, CancellationToken cancellationToken = default)
    {
        await using var connection = new SqliteConnection($"Data Source={_databasePath};Version=3;");
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = @"
            INSERT INTO SmsMessages (Id, MessageId, Sender, Body, ReceivedAtUtc, DeviceId)
            VALUES (@Id, @MessageId, @Sender, @Body, @ReceivedAtUtc, @DeviceId);
        ";
        command.Parameters.AddWithValue("@Id", message.Id.ToString());
        command.Parameters.AddWithValue("@MessageId", message.MessageId);
        command.Parameters.AddWithValue("@Sender", message.Sender);
        command.Parameters.AddWithValue("@Body", message.Body);
        command.Parameters.AddWithValue("@ReceivedAtUtc", message.ReceivedAtUtc.ToString("O"));
        command.Parameters.AddWithValue("@DeviceId", message.DeviceId);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<SmsInboundMessage>> GetRecentAsync(int limit = 100, CancellationToken cancellationToken = default)
    {
        await using var connection = new SqliteConnection($"Data Source={_databasePath};Version=3;");
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT Id, MessageId, Sender, Body, ReceivedAtUtc, DeviceId
            FROM SmsMessages
            ORDER BY ReceivedAtUtc DESC
            LIMIT @Limit;
        ";
        command.Parameters.AddWithValue("@Limit", limit);

        var messages = new List<SmsInboundMessage>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            messages.Add(new SmsInboundMessage
            {
                Id = Guid.Parse(reader.GetString(0)),
                MessageId = reader.GetString(1),
                Sender = reader.GetString(2),
                Body = reader.GetString(3),
                ReceivedAtUtc = DateTime.Parse(reader.GetString(4)),
                DeviceId = reader.GetString(5)
            });
        }

        return messages;
    }
}

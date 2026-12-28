using System.Text.Json;
using RabbitMQ.Client;
using SharedMessaging;
using TeachersService.Dto;

public class HistoryQueuePublisher : IAsyncDisposable
{
    private const string QueueName = "history.records";

    private readonly ConnectionFactory _factory;

    private IConnection? _connection;
    private IChannel? _channel;
    ILogger _logger;

    private readonly SemaphoreSlim _lock = new(1, 1);

    public HistoryQueuePublisher(
        IConfiguration configuration,
        ILogger<HistoryQueuePublisher> logger
    )
    {
        _logger = logger;
        _factory = new ConnectionFactory
        {
            HostName = configuration["RabbitMq:Host"]!,
            UserName = configuration["RabbitMq:User"]!,
            Password = configuration["RabbitMq:Password"]!,
            AutomaticRecoveryEnabled = true,
        };
    }

    private async Task<IChannel> GetChannelAsync(CancellationToken cancellationToken)
    {
        if (_connection == null || !_connection.IsOpen)
        {
            _connection = await _factory.CreateConnectionAsync();
        }

        if (_channel == null || !_channel.IsOpen)
        {
            if (_channel != null)
                await _channel.DisposeAsync();

            var options = new CreateChannelOptions(
                publisherConfirmationsEnabled: true,
                publisherConfirmationTrackingEnabled: true
            );

            _channel = await _connection.CreateChannelAsync(options);

            await _channel.QueueDeclareAsync(
                queue: QueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null,
                cancellationToken: cancellationToken
            );
        }

        return _channel;
    }

    public async Task PublishAsync(HistoryDTO record, CancellationToken cancellationToken = default)
    {
        await _lock.WaitAsync(cancellationToken);

        try
        {
            var channel = await GetChannelAsync(cancellationToken);

            var envelope = new HistoryQueueEnvelope
            {
                Type = "HistoryRecord",
                Data = JsonSerializer.SerializeToElement(record),
            };

            var body = JsonSerializer.SerializeToUtf8Bytes(envelope);

            var properties = new BasicProperties
            {
                ContentType = "application/json",
                DeliveryMode = RabbitMQ.Client.DeliveryModes.Persistent,
            };

            await channel.BasicPublishAsync(
                exchange: "",
                routingKey: QueueName,
                mandatory: true,
                basicProperties: properties,
                body: body,
                cancellationToken: cancellationToken
            );

            _logger.LogInformation(
                "RabbitMQ PUBLISH CONFIRMED: Type=HistoryRecord, Day={Day}, TeacherId={TeacherId}, WasAsked={WasAsked}",
                record.Day,
                record.TeacherId,
                record.WasAsked
            );
        }
        finally
        {
            _lock.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_channel != null)
            await _channel.DisposeAsync();

        if (_connection != null)
            await _connection.DisposeAsync();

        _lock.Dispose();
    }
}

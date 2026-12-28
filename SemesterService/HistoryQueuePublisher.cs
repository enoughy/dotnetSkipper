using System.Text.Json;
using RabbitMQ.Client;
using SharedMessaging;

namespace SharedMessaging;

public sealed class HistoryQueuePublisher : BackgroundService
{
    private const string RecordsQueue = "history.records";
    private const string CompletedQueue = "history.completed";

    private readonly IConfiguration _configuration;
    private readonly ILogger<HistoryQueuePublisher> _logger;

    private readonly SemaphoreSlim _publishLock = new(1, 1);

    private readonly TaskCompletionSource<IChannel> _channelReady = new(
        TaskCreationOptions.RunContinuationsAsynchronously
    );

    public HistoryQueuePublisher(
        IConfiguration configuration,
        ILogger<HistoryQueuePublisher> logger
    )
    {
        _configuration = configuration;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            var factory = new ConnectionFactory
            {
                HostName = _configuration["RabbitMq:Host"]!,
                UserName = _configuration["RabbitMq:User"]!,
                Password = _configuration["RabbitMq:Password"]!,
                AutomaticRecoveryEnabled = true,
            };

            await using var connection = await factory.CreateConnectionAsync();

            var channelOptions = new CreateChannelOptions(
                publisherConfirmationsEnabled: true,
                publisherConfirmationTrackingEnabled: true
            );

            await using var channel = await connection.CreateChannelAsync(channelOptions);

            await channel.QueueDeclareAsync(
                queue: RecordsQueue,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null
            );

            await channel.QueueDeclareAsync(
                queue: CompletedQueue,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null
            );

            _logger.LogInformation("HistoryQueuePublisher connected to RabbitMQ.");

            _channelReady.TrySetResult(channel);

            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { }
        catch (Exception ex)
        {
            _logger.LogError(ex, "HistoryQueuePublisher failed.");

            _channelReady.TrySetException(ex);

            throw;
        }
        finally
        {
            if (!_channelReady.Task.IsCompleted)
                _channelReady.TrySetCanceled(stoppingToken);
        }
    }
}

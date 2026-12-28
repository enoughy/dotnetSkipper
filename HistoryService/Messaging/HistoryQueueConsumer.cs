using System.Text.Json;
using HistoryService.Dto;
using HistoryService.HistoryAppService;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using SharedMessaging;

namespace HistoryService.Messaging;

public class HistoryQueueConsumer : BackgroundService
{
    private const string QueueName = "history.records";

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IConfiguration _configuration;
    private readonly ILogger<HistoryQueueConsumer> _logger;
    private readonly SharedMessaging.HistoryQueuePublisher _historyPublisher;

    public HistoryQueueConsumer(
        IServiceScopeFactory scopeFactory,
        IConfiguration configuration,
        ILogger<HistoryQueueConsumer> logger,
        HistoryQueuePublisher historyPublisher
    )
    {
        _scopeFactory = scopeFactory;
        _configuration = configuration;
        _logger = logger;
        _historyPublisher = historyPublisher;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory
        {
            HostName = _configuration["RabbitMq:Host"]!,
            UserName = _configuration["RabbitMq:User"]!,
            Password = _configuration["RabbitMq:Password"]!,
            ConsumerDispatchConcurrency = 1,
            AutomaticRecoveryEnabled = true,
        };

        await using var connection = await factory.CreateConnectionAsync();

        await using var channel = await connection.CreateChannelAsync();

        await channel.QueueDeclareAsync(
            queue: QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null
        );

        await channel.BasicQosAsync(prefetchSize: 0, prefetchCount: 1, global: false);

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (_, eventArgs) =>
        {
            try
            {
                byte[] body = eventArgs.Body.ToArray();

                var envelope = JsonSerializer.Deserialize<HistoryQueueEnvelope>(body);

                if (envelope == null)
                    throw new InvalidOperationException("Received empty message.");

                await using var scope = _scopeFactory.CreateAsyncScope();

                var service =
                    scope.ServiceProvider.GetRequiredService<HistoryAppService.HistoryAppService>();

                switch (envelope.Type)
                {
                    case "HistoryRecord":
                    {
                        var record = envelope.Data.Deserialize<HistoryDTO>();

                        if (record == null)
                            throw new InvalidOperationException("Invalid history record.");

                        await service.SaveRecordAsync(record, stoppingToken);

                        bool isCompleted = await service.IsDayCompletedAsync(
                            record.Day,
                            stoppingToken
                        );

                        if (isCompleted)
                        {
                            await _historyPublisher.PublishDayProcessedAsync(
                                record.Day,
                                stoppingToken
                            );

                            _logger.LogInformation(
                                "All 6 teachers processed day {Day}. Confirmation sent.",
                                record.Day
                            );
                        }

                        break;
                    }

                    default:
                        throw new InvalidOperationException(
                            $"Unknown message type: {envelope.Type}"
                        );
                }

                await channel.BasicAckAsync(eventArgs.DeliveryTag, multiple: false);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing history message.");

                try
                {
                    await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);

                    await channel.BasicNackAsync(
                        eventArgs.DeliveryTag,
                        multiple: false,
                        requeue: true
                    );
                }
                catch (OperationCanceledException) { }
            }
        };

        await channel.BasicConsumeAsync(queue: QueueName, autoAck: false, consumer: consumer);

        _logger.LogInformation("HistoryQueueConsumer started.");

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}

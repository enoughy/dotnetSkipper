using System.Collections.Concurrent;
using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using SharedMessaging;

namespace SharedMessaging;

public sealed class HistoryCompletionWaiter : BackgroundService
{
    private const string QueueName = "history.completed";

    private readonly IConfiguration _configuration;
    private readonly ILogger<HistoryCompletionWaiter> _logger;

    private readonly TaskCompletionSource<bool> _ready = new(
        TaskCreationOptions.RunContinuationsAsynchronously
    );

    private readonly ConcurrentDictionary<int, byte> _receivedDays = new();

    private readonly ConcurrentDictionary<int, TaskCompletionSource<bool>> _waiters = new();

    public HistoryCompletionWaiter(
        IConfiguration configuration,
        ILogger<HistoryCompletionWaiter> logger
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
                ConsumerDispatchConcurrency = 1,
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

                    if (envelope == null || envelope.Type != "HistoryDayProcessed")
                    {
                        throw new InvalidOperationException("Invalid completion message.");
                    }

                    var message = envelope.Data.Deserialize<HistoryDayProcessed>();

                    if (message == null)
                    {
                        throw new InvalidOperationException("Empty completion message.");
                    }

                    _receivedDays.TryAdd(message.Day, 0);

                    if (_waiters.TryGetValue(message.Day, out var waiter))
                    {
                        waiter.TrySetResult(true);
                    }

                    _logger.LogInformation("Received confirmation for day {Day}", message.Day);

                    await channel.BasicAckAsync(eventArgs.DeliveryTag, multiple: false);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing completion message.");

                    await channel.BasicNackAsync(
                        eventArgs.DeliveryTag,
                        multiple: false,
                        requeue: true
                    );
                }
            };

            await channel.BasicConsumeAsync(queue: QueueName, autoAck: false, consumer: consumer);

            _logger.LogInformation("HistoryCompletionWaiter is listening.");

            _ready.TrySetResult(true);

            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            _ready.TrySetCanceled(stoppingToken);
        }
        catch (Exception ex)
        {
            _ready.TrySetException(ex);

            _logger.LogError(ex, "HistoryCompletionWaiter failed.");

            throw;
        }
    }

    public async Task WaitForDayProcessedAsync(
        int day,
        CancellationToken cancellationToken = default
    )
    {
        await _ready.Task.WaitAsync(cancellationToken);

        if (_receivedDays.TryRemove(day, out _))
            return;

        var waiter = _waiters.GetOrAdd(day, _ => new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously
        ));

        if (_receivedDays.TryRemove(day, out _))
            waiter.TrySetResult(true);

        try
        {
            _logger.LogInformation("Waiting for HistoryService. Day: {Day}", day);

            await waiter.Task.WaitAsync(cancellationToken);
        }
        finally
        {
            _waiters.TryRemove(day, out _);
            _receivedDays.TryRemove(day, out _);
        }

        _logger.LogInformation("Day {Day} confirmed. Starting next day.", day);
    }
}

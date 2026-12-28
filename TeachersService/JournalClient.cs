using System.Net;
using System.Net.Http.Json;
using TeachersService.Dto;

public class JournalClient : IJournal
{
    private readonly HttpClient _httpClient;
    private readonly HistoryQueuePublisher _publisher;

    public JournalClient(HttpClient httpClient, HistoryQueuePublisher publisher)
    {
        _httpClient = httpClient;
        _publisher = publisher;
    }

    public async Task AddRecord(
        int day,
        int teacherId,
        bool wasAsked,
        CancellationToken cancellationToken = default
    )
    {
        var record = new HistoryDTO(day, teacherId, wasAsked);

        await _publisher.PublishAsync(record, cancellationToken);
    }

    public async Task<bool> WasAsked(
        int day,
        int teacherId,
        CancellationToken cancellationToken = default
    )
    {
        var timeout = DateTime.UtcNow.AddSeconds(20);

        while (DateTime.UtcNow < timeout)
        {
            cancellationToken.ThrowIfCancellationRequested();

            using var response = await _httpClient.GetAsync(
                $"/get/{day}/{teacherId}",
                cancellationToken
            );

            if (response.StatusCode == HttpStatusCode.Accepted)
            {
                await Task.Delay(200, cancellationToken);
                continue;
            }

            response.EnsureSuccessStatusCode();

            var answer = await response.Content.ReadFromJsonAsync<HistoryDTO>(
                cancellationToken: cancellationToken
            );

            return answer?.WasAsked
                ?? throw new InvalidOperationException(
                    "HistoryService returned an empty response."
                );
        }

        throw new TimeoutException($"History for day {day}, teacher {teacherId} is not ready.");
    }
}

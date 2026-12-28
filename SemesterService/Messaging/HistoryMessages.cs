using System.Text.Json;

namespace SharedMessaging;

public class HistoryQueueEnvelope
{
    public string Type { get; set; } = "";

    public JsonElement Data { get; set; }
}

public class DaySubmissionCompleted
{
    public int Day { get; set; }
}

public class HistoryDayProcessed
{
    public int Day { get; set; }
}

using System.Text.Json;

namespace SharedMessaging;

public class DaySubmissionCompleted
{
    public int Day { get; set; }
}

public class HistoryDayProcessed
{
    public int Day { get; set; }
}

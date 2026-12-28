using System.Text.Json;

namespace SharedMessaging;

public class HistoryQueueEnvelope
{
    public string Type { get; set; } = "";

    public JsonElement Data { get; set; }
}

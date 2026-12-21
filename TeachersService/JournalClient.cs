using TeachersService.Dto;

public class JournalClient : IJournal
{

    private readonly HttpClient _httpClient;

    public JournalClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public void AddRecord(int day, int teacherId, bool wasAsked)
    {
        AddRecordReq(teacherId, day, wasAsked);
    }

    public async Task<bool> WasAsked(int teacherId, int day)
    {
        var answer = await getWasAsked(teacherId, day) ?? throw new ArgumentException("erorr");
        return answer.WasAsked;
    }

    private async Task<HistoryDTO?> getWasAsked(int teacherId, int day)
    {
        var response = await _httpClient.GetAsync($"/get/{day}/{teacherId}");

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<HistoryDTO>();
    }

    private async void AddRecordReq(int teacherId, int day, bool wasAsked)
    {
        var response = await _httpClient.PostAsJsonAsync("/post",
            new HistoryDTO(day, teacherId, wasAsked));

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return;

        response.EnsureSuccessStatusCode();
    }
}

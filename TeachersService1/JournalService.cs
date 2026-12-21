using TeachersService1.Dto;

public class JournalService : IJournal
{

    private readonly HttpClient _httpClient;

    public JournalService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public void AddRecord(int day, int teacherId, bool wasAsked)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> WasAsked(int teacherId, int day)
    {
        var answer = await getWasAsked(teacherId, day) ?? throw new ArgumentException("erorr");
        return answer.WasAsked;
    }

    public async Task<HistoryDTO?> getWasAsked(int teacherId, int day)
    {
        var response = await _httpClient.GetAsync($"/get/{day}/{teacherId}");

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<HistoryDTO>();
    }

}

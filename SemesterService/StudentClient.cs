public class StudentClient
{

    private readonly HttpClient _httpClient;

    public StudentClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<bool> StudentWantToSkip(int day, int teacherId)
    {
        var response = await _httpClient.GetAsync($"/wantToSkip/{day}/{teacherId}");
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<bool>();
    }

    public async void StudentWasExpeled()
    {
        var response = await _httpClient.GetAsync("/wasExpeled");
        response.EnsureSuccessStatusCode();
    }

}

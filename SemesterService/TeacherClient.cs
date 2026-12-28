using SemesterService.Dto;

public class TeacherClient
{
    private readonly HttpClient _httpClient;

    public TeacherClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<bool> TeacherWantToAsk(int day, Teacher teacher, bool studentIsHere)
    {
        System.Console.WriteLine("DAY !!!!! " + day);
        using var request = new HttpRequestMessage(HttpMethod.Get, $"{teacher.URL}/do-lesson")
        {
            Content = JsonContent.Create(new DoLessonDTO(day, 0, studentIsHere)),
        };

        using var response = await _httpClient.SendAsync(request);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<bool>();
    }

    public async void StudentWasExpeled()
    {
        var response = await _httpClient.GetAsync("/wasExpeled");
        response.EnsureSuccessStatusCode();
    }
}

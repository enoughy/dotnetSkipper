
public class ExpellClient
{
    private readonly HttpClient _httpClient;

    public ExpellClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async void Expell(int studentId)
    {
        var response = await _httpClient.GetAsync($"/expell/{studentId}");

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return;

        response.EnsureSuccessStatusCode();
    }

}


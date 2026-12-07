
using System.Net.Http.Headers;

namespace HahuEvents.Desktop.Services;

public class ApiClient
{
    public HttpClient HttpClient { get; }

    public ApiClient(string baseUrl)
    {
        HttpClient = new HttpClient
        {
            BaseAddress = new Uri(baseUrl)
        };

        HttpClient.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));
    }
}

using System.Net.Http.Json;
using HahuEvents.Desktop.DTOs;

namespace HahuEvents.Desktop.Services;

public sealed class ReportApiService
{
    private readonly HttpClient _httpClient;

    public ReportApiService(ApiClient apiClient)
    {
        _httpClient = apiClient.HttpClient;
    }

    public async Task<List<EventReportDto>> GetMineAsync()
    {
        var reports = await _httpClient.GetFromJsonAsync<List<EventReportDto>>(
            "api/reports/mine");

        return reports ?? new List<EventReportDto>();
    }

    public async Task<List<EventReportDto>> GetSystemAsync()
    {
        var reports = await _httpClient.GetFromJsonAsync<List<EventReportDto>>(
            "api/reports/system");

        return reports ?? new List<EventReportDto>();
    }
}

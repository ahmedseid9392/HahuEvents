using System.Net.Http.Json;
using HahuEvents.Desktop.DTOs;

namespace HahuEvents.Desktop.Services;

public sealed class AdminDashboardApiService
{
    private readonly HttpClient _httpClient;

    public AdminDashboardApiService(ApiClient apiClient)
    {
        _httpClient = apiClient.HttpClient;
    }

    public async Task<AdminDashboardDto> GetDashboardAsync()
    {
        return await _httpClient.GetFromJsonAsync<AdminDashboardDto>(
            "api/admin/dashboard")
            ?? throw new InvalidOperationException("The API returned no dashboard data.");
    }

    public async Task<List<AdminOrganizerDto>> GetOrganizersAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<AdminOrganizerDto>>(
            "api/admin/organizers")
            ?? throw new InvalidOperationException("The API returned no organizer data.");
    }

    public async Task UpdateOrganizerStatusAsync(int organizerId, bool isActive)
    {
        using var response = await _httpClient.PutAsJsonAsync(
            $"api/admin/organizers/{organizerId}/status",
            new { IsActive = isActive });

        response.EnsureSuccessStatusCode();
    }
}

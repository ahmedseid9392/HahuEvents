using System.Net.Http.Json;
using HahuEvents.Desktop.DTOs;

namespace HahuEvents.Desktop.Services;

public sealed class RegistrationApiService
{
    private readonly HttpClient _httpClient;

    public RegistrationApiService(ApiClient apiClient)
    {
        _httpClient = apiClient.HttpClient;
    }

    public async Task<List<RegistrationDto>> GetForEventAsync(int eventId)
    {
        var registrations = await _httpClient.GetFromJsonAsync<List<RegistrationDto>>(
            $"api/events/{eventId}/registrations");

        return registrations ?? new List<RegistrationDto>();
    }

    public async Task RegisterParticipantAsync(
        int eventId,
        CreateParticipantRegistrationDto request)
    {
        using var response = await _httpClient.PostAsJsonAsync(
            $"api/events/{eventId}/registrations",
            request);

        if (response.IsSuccessStatusCode)
            return;

        var problem = await response.Content.ReadFromJsonAsync<ApiProblemDetails>();
        throw new HttpRequestException(
            problem?.Detail ??
            problem?.Title ??
            $"The API returned HTTP {(int)response.StatusCode}.",
            inner: null,
            response.StatusCode);
    }

    public async Task UpdateAttendanceAsync(
        int eventId,
        int registrationId,
        string attendanceStatus)
    {
        using var response = await _httpClient.PatchAsJsonAsync(
            $"api/events/{eventId}/registrations/{registrationId}/attendance",
            new UpdateAttendanceDto(attendanceStatus));

        if (response.IsSuccessStatusCode)
            return;

        var problem = await response.Content.ReadFromJsonAsync<ApiProblemDetails>();
        throw new HttpRequestException(
            problem?.Detail ??
            problem?.Title ??
            $"The API returned HTTP {(int)response.StatusCode}.",
            inner: null,
            response.StatusCode);
    }
}

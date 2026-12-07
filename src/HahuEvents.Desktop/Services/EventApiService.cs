
using System.Net.Http.Json;
using HahuEvents.Desktop.DTOs;

namespace HahuEvents.Desktop.Services;

public class EventApiService
{
    private readonly HttpClient _httpClient;

    public EventApiService(ApiClient apiClient)
    {
        _httpClient = apiClient.HttpClient;
    }

    // Get all events
    public async Task<List<EventDto>> GetAllAsync()
    {
        var events = await _httpClient.GetFromJsonAsync<List<EventDto>>(
            "api/events");

        return events ?? new List<EventDto>();
    }

    public async Task<List<EventDto>> GetMineAsync()
    {
        var events = await _httpClient.GetFromJsonAsync<List<EventDto>>(
            "api/events/mine");

        return events ?? new List<EventDto>();
    }

    // Get event by ID
    public async Task<EventDto?> GetByIdAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<EventDto>(
            $"api/events/{id}");
    }

    // Create event
    public async Task<EventDto?> CreateAsync(CreateEventDto dto)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "api/events", dto);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<EventDto>();
    }

    // Update event
    public async Task UpdateAsync(int id, UpdateEventDto dto)
    {
        var response = await _httpClient.PutAsJsonAsync(
            $"api/events/{id}", dto);

        response.EnsureSuccessStatusCode();
    }

    // Delete event
    public async Task DeleteAsync(int id)
    {
        var response = await _httpClient.DeleteAsync(
            $"api/events/{id}");

        response.EnsureSuccessStatusCode();
    }
}

using System.Net;
using System.Net.Http.Json;
using HahuEvents.Desktop.Models;

namespace HahuEvents.Desktop.Services;

public sealed class AuthApiService
{
    private readonly ApiClient _apiClient;

    public AuthApiService(ApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public Task<AuthResponseDto> LoginAsync(string username, string password)
    {
        return SendAuthenticationRequestAsync(
            "api/auth/login",
            new LoginRequestDto(username, password));
    }

    public Task<AuthResponseDto> RegisterOrganizerAsync(
        string fullName,
        string username,
        string password)
    {
        return SendAuthenticationRequestAsync(
            "api/auth/organizers/register",
            new RegisterOrganizerRequestDto(fullName, username, password));
    }

    public void Logout()
    {
        _apiClient.ClearAccessToken();
    }

    private async Task<AuthResponseDto> SendAuthenticationRequestAsync<TRequest>(
        string route,
        TRequest request)
    {
        using var response = await _apiClient.HttpClient.PostAsJsonAsync(route, request);

        if (!response.IsSuccessStatusCode)
        {
            var problem = await response.Content.ReadFromJsonAsync<ApiProblemDetails>();
            var message = problem?.Detail ??
                problem?.Title ??
                $"The API returned HTTP {(int)response.StatusCode}.";

            throw new HttpRequestException(
                message,
                inner: null,
                response.StatusCode);
        }

        var authentication = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
        if (authentication?.User is null ||
            string.IsNullOrWhiteSpace(authentication.AccessToken))
        {
            throw new InvalidOperationException(
                "The API returned an incomplete authentication response.");
        }

        _apiClient.SetAccessToken(authentication.AccessToken);
        return authentication;
    }
}

using HahuEvents.Desktop.Forms;
using HahuEvents.Desktop.Services;

namespace HahuEvents.Desktop;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        var apiBaseUrl = Environment.GetEnvironmentVariable("HAHUEVENTS_API_URL")
            ?? "https://localhost:7218/";
        var apiClient = new ApiClient(apiBaseUrl);
        var authApiService = new AuthApiService(apiClient);
        var eventApiService = new EventApiService(apiClient);
        var registrationApiService = new RegistrationApiService(apiClient);
        var adminDashboardApiService = new AdminDashboardApiService(apiClient);
        var reportApiService = new ReportApiService(apiClient);
        Application.Run(new LoginForm(
            authApiService,
            eventApiService,
            registrationApiService,
            adminDashboardApiService,
            reportApiService));
    }
}
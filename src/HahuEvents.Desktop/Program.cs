using HahuEvents.Desktop.Forms;
using HahuEvents.Desktop.Services;

namespace HahuEvents.Desktop;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        var apiClient = new ApiClient("https://localhost:7218/");
        var eventApiService = new EventApiService(apiClient);
        Application.Run(new OrganizerDashboardForm(eventApiService));
    }
}

namespace HahuEvents.Desktop.Models;

public class CreateEventDto
{
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTime EventDate { get; set; }

    public string Location { get; set; } = string.Empty;

    public int Capacity { get; set; }

    public string Status { get; set; } = "Pending";

    public int OrganizerId { get; set; }
}

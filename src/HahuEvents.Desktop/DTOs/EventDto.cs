
namespace HahuEvents.Desktop.DTOs;

public class EventDto
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTime EventDate { get; set; }

    public string Location { get; set; } = string.Empty;

    public int Capacity { get; set; }

    public string Status { get; set; } = string.Empty;

    public int OrganizerId { get; set; }

    public int RegistrationCount { get; set; }
}

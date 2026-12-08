namespace HahuEvents.Desktop.DTOs;

public sealed class AdminDashboardDto
{
    public int TotalEvents { get; set; }

    public int TotalOrganizers { get; set; }

    public int TotalParticipants { get; set; }

    public int TotalRegistrations { get; set; }

    public List<EventDto> UpcomingAndPublishedEvents { get; set; } = new();
}

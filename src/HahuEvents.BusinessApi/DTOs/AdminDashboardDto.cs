namespace HahuEvents.BusinessApi.DTOs;

public sealed class AdminDashboardDto
{
    public int TotalEvents { get; set; }

    public int TotalOrganizers { get; set; }

    public int TotalParticipants { get; set; }

    public int TotalRegistrations { get; set; }

    public List<EventResponseDto> UpcomingAndPublishedEvents { get; set; } = new();
}

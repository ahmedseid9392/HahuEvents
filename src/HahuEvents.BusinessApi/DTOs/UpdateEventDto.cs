using System.ComponentModel.DataAnnotations;

namespace HahuEvents.BusinessApi.DTOs;

public class UpdateEventDto
{
    [Required]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    [Required]
    public DateTime EventDate { get; set; }

    [Required]
    public string Location { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int Capacity { get; set; }

    [Required]
    public string Status { get; set; } = "Draft";
}
using System.ComponentModel.DataAnnotations;

namespace HahuEvents.BusinessApi.DTOs;

public sealed class UpdateOrganizerStatusDto
{
    [Required]
    public bool? IsActive { get; set; }
}

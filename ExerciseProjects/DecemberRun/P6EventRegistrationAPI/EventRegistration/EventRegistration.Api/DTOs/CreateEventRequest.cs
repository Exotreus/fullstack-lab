using System.ComponentModel.DataAnnotations;

namespace EventRegistration.Api.DTOs;

public class CreateEventRequest {
    [Required, MaxLength(30)]
    public string Title { get; set; } = string.Empty;
    [Required]
    public DateTime? StartDate { get; set; }
    [Required, Range(1, int.MaxValue)]
    public int MaxGuests { get; set; }
}
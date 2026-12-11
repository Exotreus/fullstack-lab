namespace EventRegistration.Api.Models;

public class Event {
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime StartDate { get; set; } = DateTime.MinValue;
    public int MaxGuests { get; set; }
}
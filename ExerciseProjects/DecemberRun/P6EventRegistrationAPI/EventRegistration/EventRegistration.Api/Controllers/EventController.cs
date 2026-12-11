using EventRegistration.Api.DTOs;
using EventRegistration.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace EventRegistration.Api.Controllers;

[ApiController]
[Route("api/events")]
public class EventController : ControllerBase {
    public static List<Event> Events { get; private set; } = [];

    [HttpGet]
    public ActionResult<List<Event>> GetAll() {
        return Events;
    }

    [HttpGet("{id}")]
    public ActionResult<Event> GetById(int id) {
        Event? @event = Events.FirstOrDefault(t => t.Id == id);

        if (@event == null) {
            return NotFound(new ProblemDetails { Title = "Event not found", Detail = $"No event with id {id} was found." });
        }

        return @event;
    }

    [HttpPost]
    public ActionResult<Event> CreateEvent(CreateEventRequest createEventRequest) {
        if (!ModelState.IsValid) {
            return ValidationProblem(ModelState);
        }

        Event newEvent = new() {
            Id = Events.Count == 0 ? 1 : Events.Max(e => e.Id) + 1,
            Title = createEventRequest.Title,
            StartDate = createEventRequest.StartDate!.Value,
            MaxGuests = createEventRequest.MaxGuests
        };

        Events.Add(newEvent);

        return CreatedAtAction(nameof(GetById), new { id = newEvent.Id }, newEvent);
    }
}
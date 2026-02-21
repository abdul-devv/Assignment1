using Microsoft.AspNetCore.Mvc;
using EventManagement.Api.Models;
using EventManagement.Api.Services;

namespace EventManagement.Api.Controllers;

[ApiController]
[Route("api/registrations")]
[Route("api/events/{eventId}/registrations")]
public class RegistrationsController : ControllerBase
{
    private readonly IRegistrationService _registrationService;

    public RegistrationsController(IRegistrationService registrationService)
    {
        _registrationService = registrationService;
    }

    [HttpGet]
    public ActionResult<IEnumerable<Registration>> GetRegistrations()
    {
        var registrations = _registrationService.GetRegistrations();
        return Ok(registrations);
    }

    [HttpGet("{id:guid}")]
    public ActionResult<Registration> GetRegistrationById(Guid id)
    {
        var registration = _registrationService.GetRegistrationById(id);
        if (registration is null)
        {
            return NotFound();
        }

        return Ok(registration);
    }

    [HttpPost]
    public ActionResult<Registration> CreateRegistration([FromBody] Registration input, [FromRoute] Guid? eventId = null)
    {
        // If eventId is provided in the route, use it
        if (eventId.HasValue && eventId != Guid.Empty)
        {
            input.EventId = eventId.Value;
        }

        // Validate eventId
        if (input.EventId == Guid.Empty)
        {
            return BadRequest("EventId is required.");
        }

        if (input.UserId == Guid.Empty)
        {
            return BadRequest("UserId is required.");
        }

        if (string.IsNullOrWhiteSpace(input.Status))
        {
            return BadRequest("Status is required.");
        }

        var created = _registrationService.CreateRegistration(input);
        return CreatedAtAction(nameof(GetRegistrationById), new { id = created.Id }, created);
    }
}
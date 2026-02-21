using EventManagement.Api.Models;

namespace EventManagement.Api.Services;

public interface IRegistrationService
{
    IEnumerable<Registration> GetRegistrations();
    Registration? GetRegistrationById(Guid id);
    Registration CreateRegistration(Registration request);
}
using EventManagement.Api.Models;
using EventManagement.Api.Repositories;

namespace EventManagement.Api.Services;

public class RegistrationService : IRegistrationService
{
    private readonly IRegistrationRepository _registrationRepository;

    public RegistrationService(IRegistrationRepository registrationRepository)
    {
        _registrationRepository = registrationRepository;
    }

    public IEnumerable<Registration> GetRegistrations()
    {
        return _registrationRepository.GetAll();
    }

    public Registration? GetRegistrationById(Guid id)
    {
        return _registrationRepository.GetById(id);
    }

    public Registration CreateRegistration(Registration request)
    {
        var registration = new Registration
        {
            EventId = request.EventId,
            UserId = request.UserId,
            Status = request.Status
        };

        return _registrationRepository.Add(registration);
    }
}
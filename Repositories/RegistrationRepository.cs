using EventManagement.Api.Models;

namespace EventManagement.Api.Repositories;

public class RegistrationRepository : IRegistrationRepository
{
    private readonly List<Registration> _registrations = new();

    public List<Registration> GetAll()
    {
        return _registrations;
    }

    public Registration? GetById(Guid id)
    {
        return _registrations.FirstOrDefault(r => r.Id == id);
    }

    public Registration Add(Registration registration)
    {
        registration.Id = Guid.NewGuid();
        registration.RegisteredAt = DateTime.UtcNow;
        _registrations.Add(registration);
        return registration;
    }
}
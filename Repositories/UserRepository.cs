using EventManagement.Api.Models;

namespace EventManagement.Api.Repositories;

public class UserRepository : IUserRepository
{
    private readonly List<User> _users = new();

    public List<User> GetAll()
    {
        return _users;
    }

    public User? GetById(Guid id)
    {
        return _users.FirstOrDefault(u => u.Id == id);
    }

    public User Add(User user)
    {
        user.Id = Guid.NewGuid();
        user.CreatedAt = DateTime.UtcNow;
        _users.Add(user);
        return user;
    }
}
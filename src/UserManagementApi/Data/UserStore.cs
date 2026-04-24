using UserManagementApi.Models;

namespace UserManagementApi.Data;

public class UserStore
{
    private readonly List<User> _users =
    [
        new User { Id = 1, Name = "Alice Johnson", Email = "alice@example.com", Age = 25 },
        new User { Id = 2, Name = "Bob Smith", Email = "bob@example.com", Age = 30 }
    ];

    private int _nextId = 3;

    public IEnumerable<User> GetAll() => _users;

    public User? GetById(int id) => _users.FirstOrDefault(u => u.Id == id);

    public User Add(User user)
    {
        user.Id = _nextId++;
        _users.Add(user);
        return user;
    }

    public bool Update(int id, User updatedUser)
    {
        var existing = GetById(id);
        if (existing is null)
        {
            return false;
        }

        existing.Name = updatedUser.Name;
        existing.Email = updatedUser.Email;
        existing.Age = updatedUser.Age;
        return true;
    }

    public bool Delete(int id)
    {
        var user = GetById(id);
        if (user is null)
        {
            return false;
        }

        _users.Remove(user);
        return true;
    }
}

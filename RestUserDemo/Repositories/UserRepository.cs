using RestUserDemo.Models;
using System.Collections.Concurrent;

namespace RestUserDemo.Repositories;

public class UserRepository
{
    private readonly ConcurrentDictionary<int, User> _users = new();
    private int _nextId = 1;

    public IEnumerable<User> GetAll() => _users.Values;

    public User? Get(int id) => _users.TryGetValue(id, out var user) ? user : null;

    public User Create(User user)
    {
        user.Id = _nextId++;
        _users[user.Id] = user;
        return user;
    }

    public User? Update(User user)
    {
        if (!_users.ContainsKey(user.Id)) return null;
        _users[user.Id] = user;
        return user;
    }

    public bool Delete(int id) => _users.TryRemove(id, out _);
}

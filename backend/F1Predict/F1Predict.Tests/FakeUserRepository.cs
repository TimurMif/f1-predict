using F1Predict.Application.Interfaces;
using F1Predict.Domain.Models;

namespace F1Predict.Tests;

/// <summary>
/// Живой in-memory репозиторий вместо мока: наглядно видно состояние данных до/после.
/// </summary>
internal sealed class FakeUserRepository : IRepository<User>
{
    private readonly List<User> _users;
    private int _nextId;

    public FakeUserRepository(params User[] users)
    {
        _users = users.ToList();
        _nextId = _users.Count == 0 ? 1 : _users.Max(u => u.Id) + 1;
    }

    public IReadOnlyList<User> Users => _users;

    public Task<List<User>> GetAllAsync() => Task.FromResult(_users.ToList());

    public Task<User?> GetByIdAsync(int id) => Task.FromResult(_users.FirstOrDefault(u => u.Id == id));

    public Task<User> AddAsync(User entity)
    {
        entity.Id = _nextId++;
        _users.Add(entity);
        return Task.FromResult(entity);
    }

    public Task<bool> UpdateAsync(User entity)
    {
        var index = _users.FindIndex(u => u.Id == entity.Id);
        if (index < 0) return Task.FromResult(false);
        _users[index] = entity;
        return Task.FromResult(true);
    }

    public Task<bool> DeleteAsync(int id) => Task.FromResult(_users.RemoveAll(u => u.Id == id) > 0);
}
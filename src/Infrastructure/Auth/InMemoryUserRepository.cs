using Application.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace Infrastructure.Auth;

public sealed class InMemoryUserRepository : IUserRepository
{
    private readonly Dictionary<string, User> _users;
    
    public InMemoryUserRepository(IOptions<DemoUsersOptions> options, IPasswordHasher<User> passwordHasher)
    {
        _users = options.Value.Users
            .Select(u =>
                {
                    var user = new User(u.Username, u.Role);
                    user.SetPasswordHash(passwordHasher.HashPassword(user, u.Password));
                    return user;
                }).ToDictionary(u => u.Username, StringComparer.OrdinalIgnoreCase);
    }

    public User? FindByUsername(string username) => _users.GetValueOrDefault(username);
}
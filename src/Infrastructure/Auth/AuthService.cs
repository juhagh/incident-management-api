using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Auth;

public sealed class AuthService
    : IAuthService
{
    private readonly IUserRepository _repository;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly User _dummyUser;
    
    public AuthService(IUserRepository repository, IPasswordHasher<User> passwordHasher)
    {
        _repository = repository;
        _passwordHasher = passwordHasher;
        
        // Verified against when the username doesn't exist, so unknown and known
        // usernames cost the same PBKDF2 work (prevents user enumeration via timing).
        _dummyUser = new User("dummy", UserRole.Operator);
        _dummyUser.SetPasswordHash(passwordHasher.HashPassword(_dummyUser, Guid.NewGuid().ToString()));
    }
    
    public User? ValidateCredentials(string username, string password)
    {
        var user = _repository.FindByUsername(username);
        if (user is null)
        {
            _ = _passwordHasher.VerifyHashedPassword(_dummyUser, _dummyUser.PasswordHash, password);

            return null;
        }
        
        var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);

        // SuccessRehashNeeded: password is correct but the hash uses older parameters.
        // Hashes are regenerated on every startup, so there is nothing to rehash here.
        return result is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded
            ? user
            : null;
    }
}
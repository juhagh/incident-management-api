namespace Domain.Entities;

public class User
{
    public string Username { get; private set; }
    public string PasswordHash { get; private set; } = String.Empty;
    public string Role { get; private set; }

    public User(string username, string role)
    {
        Username = username;
        Role = role;
    }

    public void SetPasswordHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new ArgumentException("Password hash is required.", nameof(passwordHash));
        }

        PasswordHash = passwordHash;
    }
}
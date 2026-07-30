using ERPSample.Domain.Enums;

namespace ERPSample.Domain.Entities;

public class User
{
    private User()
    {
    }

    public User(string email, string passwordHash, UserRole role = UserRole.Employee)
    {
        Id = Guid.NewGuid();
        Email = NormalizeEmail(email);
        PasswordHash = passwordHash;
        Role = role;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public string Email { get; private set; } = default!;
    public string PasswordHash { get; private set; } = default!;
    public UserRole Role { get; private set; } = UserRole.Employee;
    public DateTime CreatedAt { get; private set; }

    public void ChangeRole(UserRole role)
    {
        Role = role;
    }

    public static string NormalizeEmail(string email)
    {
        return email.Trim().ToLowerInvariant();
    }
}


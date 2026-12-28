using TajerBox.Domain.Enums;

namespace TajerBox.Domain.Entities;

public class User : BaseEntity
{
    protected User()
    {
        PublicId = Guid.NewGuid();
    }

    public User(
        string firstName,
        string email,
        string phoneNumber,
        string country,
        Gender gender,
        string hashPassword,
        UserType userType)
        : this()
    {
        FirstName = firstName;
        Email = email;
        PhoneNumber = phoneNumber;
        Country = country;
        Gender = gender;
        HashPassword = hashPassword;
        UserType = userType;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid PublicId { get; private set; }

    public string FirstName { get; private set; } = null!;

    public string Email { get; private set; } = null!;

    public string PhoneNumber { get; private set; } = null!;

    public string Country { get; private set; } = null!;

    public Gender Gender { get; private set; }

    public UserType UserType { get; private set; }

    public string HashPassword { get; private set; } = null!;

    public DateTime CreatedAt { get; private set; }

    public DateTime? LastUpdatedAt { get; private set; }

    public DateTime? LastLogin { get; private set; }

    public bool IsDeleted { get; private set; }

    public string? RefreshToken { get; private set; }

    public DateTime? RefreshTokenExpiryTime { get; private set; }

    public void RecordSignIn(DateTime at)
    {
        LastLogin = at;
    }

    public void MarkUpdated(DateTime at)
    {
        LastUpdatedAt = at;
    }

    public void Delete(DateTime at)
    {
        IsDeleted = true;
        LastUpdatedAt = at;
    }

    public void SetRefreshToken(string refreshToken, DateTime expiryTime)
    {
        RefreshToken = refreshToken;
        RefreshTokenExpiryTime = expiryTime;
    }

    public void ClearRefreshToken()
    {
        RefreshToken = null;
        RefreshTokenExpiryTime = null;
    }
}

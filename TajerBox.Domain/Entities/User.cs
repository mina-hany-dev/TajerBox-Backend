using TajerBox.Domain.Enums;

namespace TajerBox.Domain.Entities;

/// <summary>
/// A TajerBox user: a merchant account. The properties are the columns of the user table, in the
/// order the table defines them. A user is created through the constructor and changes its own
/// state from there; nothing outside the entity writes to it.
/// </summary>
public class User : BaseEntity
{
    /// <summary>For EF Core materialisation only.</summary>
    protected User()
    {
    }

    public User(
        string firstName,
        string email,
        string phoneNumber,
        string country,
        Gender gender,
        string hashPassword)
    {
        FirstName = firstName;
        Email = email;
        PhoneNumber = phoneNumber;
        Country = country;
        Gender = gender;
        HashPassword = hashPassword;
        CreatedAt = DateTime.UtcNow;
    }

    public string FirstName { get; private set; } = null!;

    public string Email { get; private set; } = null!;

    public string PhoneNumber { get; private set; } = null!;

    /// <summary>The city or country the user is in, as text.</summary>
    public string Country { get; private set; } = null!;

    public Gender Gender { get; private set; }

    public string HashPassword { get; private set; } = null!;

    public DateTime CreatedAt { get; private set; }

    /// <summary>Last time the row was updated. Written as "PostUpdateAt" in the table.</summary>
    public DateTime? LastUpdatedAt { get; private set; }

    /// <summary>Last time the user signed in. Written as "PostLogin" in the table.</summary>
    public DateTime? LastLogin { get; private set; }

    /// <summary>Soft delete. A user is never removed from the table; this flag retires the row.</summary>
    public bool IsDeleted { get; private set; }

    /// <summary>Records that the user signed in at the given time.</summary>
    public void RecordSignIn(DateTime at)
    {
        LastLogin = at;
    }

    /// <summary>Records that the user's row was updated at the given time.</summary>
    public void MarkUpdated(DateTime at)
    {
        LastUpdatedAt = at;
    }

    /// <summary>
    /// Retires the user. The row stays in the table; the soft-delete flag is what removes it from
    /// the product.
    /// </summary>
    public void Delete(DateTime at)
    {
        IsDeleted = true;
        LastUpdatedAt = at;
    }
}

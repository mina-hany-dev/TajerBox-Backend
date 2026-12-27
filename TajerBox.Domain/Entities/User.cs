namespace TajerBox.Domain.Entities;

/// <summary>
/// A TajerBox user: a merchant account. The properties are the columns of the user table, in the
/// order the table defines them, and nothing else.
/// </summary>
public class User : BaseEntity
{
    public string FirstName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    /// <summary>The city or country the user is in, as text.</summary>
    public string Country { get; set; } = null!;

    public string HashPassword { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    /// <summary>Last time the row was updated. Written as "PostUpdateAt" in the table.</summary>
    public DateTime? LastUpdatedAt { get; set; }

    /// <summary>Last time the user signed in. Written as "PostLogin" in the table.</summary>
    public DateTime? LastLogin { get; set; }

    /// <summary>Soft delete. A user is never removed from the table; this flag retires the row.</summary>
    public bool IsDeleted { get; set; }
}

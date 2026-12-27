using TajerBox.Domain.Enums;

namespace TajerBox.Domain.Entities;

/// <summary>
/// A seller: a merchant who runs stores on TajerBox. It carries exactly what a user carries; what
/// separates the two is the kind of account, not the columns.
/// </summary>
public class Seller : User
{
    /// <summary>For EF Core materialisation only.</summary>
    protected Seller()
    {
    }

    public Seller(
        string firstName,
        string email,
        string phoneNumber,
        string country,
        Gender gender,
        string hashPassword)
        : base(firstName, email, phoneNumber, country, gender, hashPassword)
    {
    }
}

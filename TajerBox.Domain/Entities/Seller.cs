using TajerBox.Domain.Enums;

namespace TajerBox.Domain.Entities;

public class Seller : User
{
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
        : base(firstName, email, phoneNumber, country, gender, hashPassword, UserType.Seller)
    {
    }
}

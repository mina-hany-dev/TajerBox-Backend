using TajerBox.Domain.Enums;

namespace TajerBox.Domain.Entities;

public class Admin : User
{
    protected Admin()
    {
    }

    public Admin(
        string firstName,
        string email,
        string phoneNumber,
        string country,
        Gender gender,
        string hashPassword)
        : base(firstName, email, phoneNumber, country, gender, hashPassword, UserType.Admin)
    {
    }
}

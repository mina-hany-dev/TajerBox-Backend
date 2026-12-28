using TajerBox.Application.Interfaces;

namespace TajerBox.Infrastructure.Authentication;

public class BCryptPasswordHasher : IPasswordHasher
{
    public string Hash(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    public bool Verify(string password, string hashPassword)
    {
        try
        {
            return BCrypt.Net.BCrypt.Verify(password, hashPassword);
        }
        catch (Exception exception) when (exception is BCrypt.Net.SaltParseException or ArgumentException)
        {
            return false;
        }
    }
}

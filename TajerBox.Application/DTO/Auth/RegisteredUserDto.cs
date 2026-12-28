using TajerBox.Domain.Entities;
using TajerBox.Domain.Enums;

namespace TajerBox.Application.DTO.Auth;

public class RegisteredUserDto
{
    public RegisteredUserDto(User user)
    {
        PublicId = user.PublicId;
        FirstName = user.FirstName;
        Email = user.Email;
        PhoneNumber = user.PhoneNumber;
        Country = user.Country;
        Gender = user.Gender;
        CreatedAt = user.CreatedAt;
    }

    public Guid PublicId { get; }

    public string FirstName { get; }

    public string Email { get; }

    public string PhoneNumber { get; }

    public string Country { get; }

    public Gender Gender { get; }

    public DateTime CreatedAt { get; }
}

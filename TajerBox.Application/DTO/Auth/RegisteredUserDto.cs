using TajerBox.Domain.Enums;

namespace TajerBox.Application.DTO.Auth;

public class RegisteredUserDto
{
    public Guid PublicId { get; init; }

    public string FirstName { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;

    public string PhoneNumber { get; init; } = string.Empty;

    public string Country { get; init; } = string.Empty;

    public Gender Gender { get; init; }

    public DateTime CreatedAt { get; init; }
}

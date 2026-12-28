using TajerBox.Domain.Entities;
using TajerBox.Domain.Enums;

namespace TajerBox.Tests.Domain;

public class AdminTests
{
    [Fact]
    public void Admin_is_a_user_and_carries_the_same_columns()
    {
        var admin = new Admin(
            firstName: "Mina",
            email: "mina@example.com",
            phoneNumber: "+201000000000",
            country: "Egypt",
            gender: Gender.Male,
            hashPassword: "hashed");

        Assert.Equal(UserType.Admin, admin.UserType);
        Assert.IsAssignableFrom<User>(admin);
        Assert.Equal("Mina", admin.FirstName);
        Assert.Equal(Gender.Male, admin.Gender);
        Assert.NotEqual(Guid.Empty, admin.PublicId);
    }
}

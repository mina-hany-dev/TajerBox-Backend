using TajerBox.Domain.Entities;
using TajerBox.Domain.Enums;

namespace TajerBox.Tests.Domain;

public class SellerTests
{
    [Fact]
    public void Seller_is_a_user_and_carries_the_same_columns()
    {
        var seller = new Seller(
            firstName: "Mina",
            email: "mina@example.com",
            phoneNumber: "+201000000000",
            country: "Egypt",
            gender: Gender.Male,
            hashPassword: "hashed");

        Assert.Equal(UserType.Seller, seller.UserType);
        Assert.IsAssignableFrom<User>(seller);
        Assert.Equal("Mina", seller.FirstName);
        Assert.Equal(Gender.Male, seller.Gender);
        Assert.NotEqual(Guid.Empty, seller.PublicId);
        Assert.False(seller.IsDeleted);
    }
}

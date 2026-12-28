using TajerBox.Domain.Entities;
using TajerBox.Domain.Enums;

namespace TajerBox.Tests.Domain;

public class SocialMediaTests
{
    [Fact]
    public void SocialMedia_carries_its_type_and_its_store()
    {
        var socialMedia = new SocialMedia(SocialMediaType.Instagram, 3);

        Assert.Equal(SocialMediaType.Instagram, socialMedia.Type);
        Assert.Equal(3, socialMedia.StoreId);
    }

    [Fact]
    public void SocialMedia_type_has_the_five_values_in_order()
    {
        var values = Enum.GetValues<SocialMediaType>();

        Assert.Equal(
            new[]
            {
                SocialMediaType.Facebook,
                SocialMediaType.Instagram,
                SocialMediaType.Website,
                SocialMediaType.Email,
                SocialMediaType.PhoneNumber
            },
            values);
    }
}

using TajerBox.Domain.Enums;

namespace TajerBox.Domain.Entities;

public class SocialMedia : BaseEntity
{
    protected SocialMedia()
    {
    }

    public SocialMedia(SocialMediaType type, int storeId)
    {
        Type = type;
        StoreId = storeId;
    }

    public SocialMediaType Type { get; private set; }

    public int StoreId { get; private set; }

    public Store? Store { get; private set; }
}

namespace TajerBox.Domain.Entities;

public class StoreSettings : BaseEntity
{
    protected StoreSettings()
    {
    }

    public StoreSettings(
        int storeId,
        string color,
        string style,
        string returnAndExchangePolicy,
        string shippingPolicy,
        string privacyPolicy,
        string termsAndConditionsPolicy)
    {
        StoreId = storeId;
        Color = color;
        Style = style;
        ReturnAndExchangePolicy = returnAndExchangePolicy;
        ShippingPolicy = shippingPolicy;
        PrivacyPolicy = privacyPolicy;
        TermsAndConditionsPolicy = termsAndConditionsPolicy;
    }

    public int StoreId { get; private set; }

    public Store? Store { get; private set; }

    public string Color { get; private set; } = null!;

    public string Style { get; private set; } = null!;

    public string ReturnAndExchangePolicy { get; private set; } = null!;

    public string ShippingPolicy { get; private set; } = null!;

    public string PrivacyPolicy { get; private set; } = null!;

    public string TermsAndConditionsPolicy { get; private set; } = null!;
}

using TajerBox.Domain.Entities;

namespace TajerBox.Tests.Domain;

public class StoreSettingsTests
{
    [Fact]
    public void StoreSettings_carries_its_columns_and_its_store()
    {
        var settings = new StoreSettings(
            storeId: 3,
            color: "#0B1F3A",
            style: "Minimal",
            returnAndExchangePolicy: "14 days",
            shippingPolicy: "2 to 4 days",
            privacyPolicy: "We keep your data",
            termsAndConditionsPolicy: "Standard terms");

        Assert.Equal(3, settings.StoreId);
        Assert.Equal("#0B1F3A", settings.Color);
        Assert.Equal("Minimal", settings.Style);
        Assert.Equal("14 days", settings.ReturnAndExchangePolicy);
        Assert.Equal("2 to 4 days", settings.ShippingPolicy);
        Assert.Equal("We keep your data", settings.PrivacyPolicy);
        Assert.Equal("Standard terms", settings.TermsAndConditionsPolicy);
    }
}

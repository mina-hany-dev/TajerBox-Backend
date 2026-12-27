using TajerBox.Domain.Enums;

namespace TajerBox.Tests.Domain;

public class GenderTests
{
    [Fact]
    public void Gender_has_exactly_two_values()
    {
        var values = Enum.GetValues<Gender>();

        Assert.Equal(2, values.Length);
        Assert.Equal(new[] { Gender.Male, Gender.Female }, values);
    }
}

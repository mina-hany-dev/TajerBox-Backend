using TajerBox.Infrastructure.Authentication;

namespace TajerBox.Tests.Infrastructure;

public class Pbkdf2PasswordHasherTests
{
    private readonly Pbkdf2PasswordHasher _hasher = new Pbkdf2PasswordHasher();

    [Fact]
    public void The_right_password_verifies()
    {
        var hash = _hasher.Hash("Str0ngPassword!");

        Assert.True(_hasher.Verify("Str0ngPassword!", hash));
    }

    [Fact]
    public void A_wrong_password_does_not_verify()
    {
        var hash = _hasher.Hash("Str0ngPassword!");

        Assert.False(_hasher.Verify("str0ngpassword!", hash));
        Assert.False(_hasher.Verify(string.Empty, hash));
    }

    [Fact]
    public void The_same_password_hashes_differently_every_time()
    {
        var first = _hasher.Hash("Str0ngPassword!");
        var second = _hasher.Hash("Str0ngPassword!");

        Assert.NotEqual(first, second);
        Assert.True(_hasher.Verify("Str0ngPassword!", first));
        Assert.True(_hasher.Verify("Str0ngPassword!", second));
    }

    [Fact]
    public void A_malformed_stored_hash_does_not_verify()
    {
        Assert.False(_hasher.Verify("Str0ngPassword!", "not-a-hash"));
        Assert.False(_hasher.Verify("Str0ngPassword!", "100000.not-base-64.not-base-64"));
    }
}

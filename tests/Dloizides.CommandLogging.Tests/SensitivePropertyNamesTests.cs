using Dloizides.CommandLogging;
using Shouldly;

namespace Dloizides.CommandLogging.Tests;

public class SensitivePropertyNamesTests
{
    [Theory]
    [InlineData("Password")]
    [InlineData("password")]
    [InlineData("NewPassword")]
    [InlineData("ClientSecret")]
    [InlineData("AccessToken")]
    [InlineData("ApiKey")]
    [InlineData("api_key")]
    [InlineData("PrivateKey")]
    [InlineData("Credentials")]
    [InlineData("Passcode")]
    [InlineData("Pin")]
    [InlineData("DevicePin")]
    public void IsSensitive_returns_true_for_sensitive_names(string name)
    {
        SensitivePropertyNames.IsSensitive(name).ShouldBeTrue();
    }

    [Theory]
    [InlineData("Username")]
    [InlineData("Email")]
    [InlineData("FirstName")]
    [InlineData("TenantId")]
    [InlineData("Amount")]
    public void IsSensitive_returns_false_for_ordinary_names(string name)
    {
        SensitivePropertyNames.IsSensitive(name).ShouldBeFalse();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void IsSensitive_returns_false_for_null_or_empty(string? name)
    {
        SensitivePropertyNames.IsSensitive(name).ShouldBeFalse();
    }

    [Fact]
    public void AddFragment_extends_the_sensitive_set()
    {
        SensitivePropertyNames.IsSensitive("SocialSecurityNumber").ShouldBeFalse();

        SensitivePropertyNames.AddFragment("socialsecurity");

        SensitivePropertyNames.IsSensitive("SocialSecurityNumber").ShouldBeTrue();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void AddFragment_ignores_blank_input(string? fragment)
    {
        // Should not throw and should not make everything sensitive.
        SensitivePropertyNames.AddFragment(fragment!);

        SensitivePropertyNames.IsSensitive("Username").ShouldBeFalse();
    }

    [Fact]
    public void RedactedPlaceholder_is_not_empty()
    {
        SensitivePropertyNames.RedactedPlaceholder.ShouldNotBeNullOrWhiteSpace();
    }
}

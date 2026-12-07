using ServiceLib.Common;

namespace ServiceLib.Tests.Common;

public class ProfileItemFingerprintTests
{
    private static ProfileItem CreateNode() => new()
    {
        IndexId = "node-1",
        Subid = "sub-1",
        Remarks = "Germany 1",
        ConfigType = EConfigType.VLESS,
        CoreType = ECoreType.Xray,
        Address = "de.example.com",
        Port = 443,
        Password = "f7b7f0e2-0000-4000-8000-000000000001",
        Network = "ws",
        Path = "/ws",
        StreamSecurity = "tls",
        Sni = "de.example.com",
    };

    [Test]
    public async Task Of_ShouldIgnoreIdentityAndDisplayOnlyFields()
    {
        var first = CreateNode();
        var refreshed = CreateNode();
        refreshed.IndexId = "node-2";
        refreshed.Subid = "sub-1";
        refreshed.Remarks = "Germany renamed";

        await (ProfileItemFingerprint.Of(first) == ProfileItemFingerprint.Of(refreshed)).Should().BeTrue();
        await ProfileItemFingerprint.AreEquivalent(first, refreshed).Should().BeTrue();
    }

    [Test]
    [Arguments("Address", "other.example.com")]
    [Arguments("Port", "8443")]
    [Arguments("Password", "f7b7f0e2-0000-4000-8000-000000000002")]
    [Arguments("Network", "tcp")]
    [Arguments("Sni", "other.example.com")]
    [Arguments("StreamSecurity", "")]
    public async Task Of_ShouldChangeWhenConnectionParametersChange(string property, string value)
    {
        var first = CreateNode();
        var changed = CreateNode();
        typeof(ProfileItem).GetProperty(property)!.SetValue(changed,
            property == "Port" ? int.Parse(value) : value);

        await ProfileItemFingerprint.AreEquivalent(first, changed).Should().BeFalse();
    }

    [Test]
    public async Task AreEquivalent_ShouldBeFalseForMissingItem()
    {
        await ProfileItemFingerprint.AreEquivalent(null, CreateNode()).Should().BeFalse();
        await ProfileItemFingerprint.Of(null).Should().BeEqualTo(string.Empty);
    }
}

using ServiceLib.Handler.SysProxy;

namespace ServiceLib.Tests.Handler;

public class SysProxySnapshotTests
{
    [Test]
    public async Task Direct_WhenNothingWasConfigured()
    {
        var snapshot = new SysProxySnapshot();

        await snapshot.IsDirect.Should().BeTrue();
        await snapshot.RestoreType.Should().BeEqualTo(1);
        await snapshot.RestoreProxy.Should().BeEqualTo(string.Empty);
    }

    [Test]
    public async Task NamedProxy_ShouldRestoreServerAndBypassList()
    {
        var snapshot = new SysProxySnapshot
        {
            Enabled = true,
            Server = "proxy.corp.local:3128",
            Override = "*.corp.local;<local>",
        };

        await snapshot.IsDirect.Should().BeFalse();
        await snapshot.RestoreType.Should().BeEqualTo(2);
        await snapshot.RestoreProxy.Should().BeEqualTo("proxy.corp.local:3128");
    }

    [Test]
    public async Task Pac_ShouldWinOverTheNamedProxy()
    {
        var snapshot = new SysProxySnapshot
        {
            Enabled = true,
            Server = "proxy.corp.local:3128",
            AutoConfigUrl = "http://wpad.corp.local/proxy.pac",
        };

        await snapshot.IsDirect.Should().BeFalse();
        await snapshot.RestoreType.Should().BeEqualTo(4);
        await snapshot.RestoreProxy.Should().BeEqualTo("http://wpad.corp.local/proxy.pac");
    }
}

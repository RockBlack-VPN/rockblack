namespace ServiceLib.Handler.SysProxy;

public static class SysProxyHandler
{
    private static readonly string _tag = "SysProxyHandler";
    private static readonly Lazy<PacManager> _pacManager = new(() => new PacManager());

    /// <summary>Whether this process put the system proxy in place (so clearing it is ours to do).</summary>
    private static bool _applied;

    /// <summary>
    /// Applies / clears the system proxy.
    /// </summary>
    /// <returns>
    /// <c>true</c> when the requested state is in effect. A failure used to be swallowed, which left
    /// the UI claiming "proxy on" while traffic went direct.
    /// </returns>
    public static async Task<bool> UpdateSysProxy(Config config, bool forceDisable)
    {
        var applied = await UpdateSysProxyCore(config, forceDisable);
        Logging.SaveLog($"{_tag}: mode={config.SystemProxyItem.SysProxyType} forceDisable={forceDisable} applied={applied}");
        return applied;
    }

    private static async Task<bool> UpdateSysProxyCore(Config config, bool forceDisable)
    {
        var type = config.SystemProxyItem.SysProxyType;

        // A snapshot left over from a crashed run must be restored even when the current mode is
        // "unchanged" (otherwise a stale proxy stays in the registry forever).
        if (forceDisable && (type != ESysProxyType.Unchanged || SysProxySnapshot.Exists()))
        {
            type = ESysProxyType.ForcedClear;
        }

        try
        {
            var port = AppManager.Instance.GetLocalPort(EInboundProtocol.socks);
            if (port <= 0)
            {
                return false;
            }
            var applied = true;
            switch (type)
            {
                case ESysProxyType.ForcedChange when Utils.IsWindows():
                    SysProxySnapshot.CaptureIfMissing();
                    var (strProxy, strExceptions) = GetWindowsProxyString(config, port);
                    applied = ProxySettingWindows.SetProxy(strProxy, strExceptions, 2);
                    _applied = applied;
                    break;

                case ESysProxyType.ForcedChange when Utils.IsLinux():
                    var exceptions = SanitizeExceptions(config);
                    await ProxySettingLinux.SetProxy(Global.Loopback, port, exceptions);
                    _applied = true;
                    break;

                case ESysProxyType.ForcedChange when Utils.IsMacOS():
                    var exceptions2 = SanitizeExceptions(config);
                    await ProxySettingOSX.SetProxy(Global.Loopback, port, exceptions2);
                    _applied = true;
                    break;

                case ESysProxyType.ForcedClear when Utils.IsWindows():
                    var snapshot = SysProxySnapshot.Load();
                    if (snapshot != null)
                    {
                        applied = ProxySettingWindows.RestoreState(snapshot);
                        if (applied)
                        {
                            SysProxySnapshot.Delete();
                        }
                        else
                        {
                            // Keep the snapshot so the next start can try again instead of losing the
                            // user's original proxy settings.
                            Logging.SaveLog($"{_tag}: could not restore the pre-RockBlack proxy, keeping the snapshot");
                        }
                    }
                    else if (_applied)
                    {
                        applied = ProxySettingWindows.UnsetProxy();
                    }
                    if (applied)
                    {
                        _applied = false;
                    }
                    break;

                case ESysProxyType.ForcedClear when Utils.IsLinux():
                    await ProxySettingLinux.UnsetProxy();
                    _applied = false;
                    break;

                case ESysProxyType.ForcedClear when Utils.IsMacOS():
                    await ProxySettingOSX.UnsetProxy();
                    _applied = false;
                    break;

                case ESysProxyType.Pac when Utils.IsWindows():
                    SysProxySnapshot.CaptureIfMissing();
                    applied = await SetWindowsProxyPac(port);
                    _applied = applied;
                    break;
            }

            if (type != ESysProxyType.Pac && Utils.IsWindows())
            {
                _pacManager.Value.Stop();
            }
            return applied;
        }
        catch (Exception ex)
        {
            Logging.SaveLog(_tag, ex);
            return false;
        }
    }

    private static string SanitizeExceptions(Config config)
    {
        var exceptions = config.SystemProxyItem.SystemProxyExceptions;
        if (exceptions.IsNullOrEmpty())
        {
            return string.Empty;
        }

        var items = exceptions
            .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Select(item => item.Replace(" ", string.Empty))
            .Where(item => item.Length > 0);

        return string.Join(',', items);
    }

    private static (string strProxy, string strExceptions) GetWindowsProxyString(Config config, int port)
    {
        var strExceptions = config.SystemProxyItem.SystemProxyExceptions.Replace(" ", "");
        if (config.SystemProxyItem.NotProxyLocalAddress)
        {
            strExceptions = $"<local>;{strExceptions}";
        }

        var strProxy = string.Empty;
        if (config.SystemProxyItem.SystemProxyAdvancedProtocol.IsNullOrEmpty())
        {
            strProxy = $"{Global.Loopback}:{port}";
        }
        else
        {
            strProxy = config.SystemProxyItem.SystemProxyAdvancedProtocol
                .Replace("{ip}", Global.Loopback)
                .Replace("{http_port}", port.ToString())
                .Replace("{socks_port}", port.ToString());
        }

        return (strProxy, strExceptions);
    }

    [SupportedOSPlatform("windows")]
    private static async Task<bool> SetWindowsProxyPac(int port)
    {
        var portPac = AppManager.Instance.GetLocalPort(EInboundProtocol.pac);
        await _pacManager.Value.StartAsync(port, portPac);
        var strProxy = $"{Global.HttpProtocol}{Global.Loopback}:{portPac}/pac?t={DateTime.Now.Ticks}";
        return ProxySettingWindows.SetProxy(strProxy, "", 4);
    }
}

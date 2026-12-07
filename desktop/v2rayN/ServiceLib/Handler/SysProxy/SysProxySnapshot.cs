namespace ServiceLib.Handler.SysProxy;

/// <summary>
/// The Windows proxy configuration that existed before RockBlack enabled its own proxy.
/// It is written to <c>guiConfigs/sysproxy.snapshot.json</c> right before the first change and
/// restored when the proxy is switched off — or at the next start if the app was killed while
/// connected, which used to leave the machine pointing at a port nobody listened on.
/// </summary>
public sealed class SysProxySnapshot
{
    private const string _fileName = "sysproxy.snapshot.json";
    private static readonly object _lock = new();

    public bool Enabled { get; set; }
    public string Server { get; set; } = string.Empty;
    public string Override { get; set; } = string.Empty;
    public string AutoConfigUrl { get; set; } = string.Empty;

    /// <summary>No proxy was configured before us (restoring means "direct connection").</summary>
    public bool IsDirect => !Enabled || (Server.IsNullOrEmpty() && AutoConfigUrl.IsNullOrEmpty());

    /// <summary>Per-connection proxy type for <see cref="ProxySettingWindows.SetProxy"/>.</summary>
    public int RestoreType => AutoConfigUrl.IsNotEmpty() ? 4 : Enabled && Server.IsNotEmpty() ? 2 : 1;

    public string RestoreProxy => RestoreType switch
    {
        4 => AutoConfigUrl,
        2 => Server,
        _ => string.Empty,
    };

    public static string FilePath => Utils.GetConfigPath(_fileName);

    public static bool Exists()
    {
        lock (_lock)
        {
            return File.Exists(FilePath);
        }
    }

    public static SysProxySnapshot? Load()
    {
        lock (_lock)
        {
            try
            {
                var path = FilePath;
                if (!File.Exists(path))
                {
                    return null;
                }
                return JsonUtils.Deserialize<SysProxySnapshot>(File.ReadAllText(path));
            }
            catch (Exception ex)
            {
                Logging.SaveLog("SysProxySnapshot.Load", ex);
                return null;
            }
        }
    }

    public bool Save()
    {
        lock (_lock)
        {
            try
            {
                File.WriteAllText(FilePath, JsonUtils.Serialize(this, false));
                return true;
            }
            catch (Exception ex)
            {
                Logging.SaveLog("SysProxySnapshot.Save", ex);
                return false;
            }
        }
    }

    public static void Delete()
    {
        lock (_lock)
        {
            try
            {
                var path = FilePath;
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
            catch (Exception ex)
            {
                Logging.SaveLog("SysProxySnapshot.Delete", ex);
            }
        }
    }

    /// <summary>
    /// Saves the current Windows proxy state once. An existing snapshot is kept: it is the state
    /// from before RockBlack, not the state we (or a previous crash) produced.
    /// </summary>
    public static void CaptureIfMissing()
    {
        if (!Utils.IsWindows() || Exists())
        {
            return;
        }
        var current = ProxySettingWindows.GetCurrentState();
        if (current == null)
        {
            return;
        }
        current.Save();
    }
}

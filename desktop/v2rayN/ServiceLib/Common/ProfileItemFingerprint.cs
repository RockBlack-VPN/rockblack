namespace ServiceLib.Common;

/// <summary>
/// Stable fingerprint of everything in a <see cref="ProfileItem"/> that the core needs to build a
/// connection. Subscription refreshes recreate the rows (and their IndexIds), so comparing IndexIds
/// cannot tell whether the running tunnel is still up to date; comparing this fingerprint can.
/// Fields that do not affect the tunnel (id, subscription id, display name, ordering) are ignored.
/// </summary>
public static class ProfileItemFingerprint
{
    private static readonly string[] _ignoredProperties =
    [
        nameof(ProfileItem.IndexId),
        nameof(ProfileItem.Subid),
        nameof(ProfileItem.Remarks),
        nameof(ProfileItem.IsSub),
        nameof(ProfileItem.DisplayLog),
        nameof(ProfileItem.ConfigVersion),
        nameof(ProfileItem.PreSocksPort),
    ];

    public static string Of(ProfileItem? item)
    {
        if (item == null)
        {
            return string.Empty;
        }
        try
        {
            var node = JsonNode.Parse(JsonUtils.Serialize(item)) as JsonObject ?? new JsonObject();
            foreach (var name in _ignoredProperties)
            {
                node.Remove(name);
            }
            return node.ToJsonString();
        }
        catch (Exception ex)
        {
            Logging.SaveLog("ProfileItemFingerprint", ex);
            return string.Empty;
        }
    }

    /// <summary>True when both items describe the same connection parameters.</summary>
    public static bool AreEquivalent(ProfileItem? left, ProfileItem? right)
    {
        var a = Of(left);
        return a.IsNotEmpty() && a == Of(right);
    }
}

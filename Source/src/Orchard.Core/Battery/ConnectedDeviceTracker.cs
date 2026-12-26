namespace Orchard.Core.Battery;

/// <summary>
/// Decides when to show the "connected" card with a device's battery level: once each time a device connects, not for
/// the devices that were already there when Orchard started. It waits a moment for the first battery reading, and keeps
/// a device back while the PC is locked or a full-screen app is on, but only for a short time.
/// </summary>
public sealed class ConnectedDeviceTracker
{
    /// <summary>How long to wait for a battery reading before showing the card without one.</summary>
    public static readonly TimeSpan BatteryWait = TimeSpan.FromSeconds(6);

    /// <summary>A card that could not be shown this long after the device connected is no longer news.</summary>
    public static readonly TimeSpan Expiry = TimeSpan.FromMinutes(2);

    private readonly Dictionary<string, DateTime> pending = new(StringComparer.OrdinalIgnoreCase);
    private HashSet<string>? known;

    /// <summary>True while a device that just connected has no battery reading yet: scan again soon.</summary>
    public bool WaitingForBattery { get; private set; }

    /// <summary>Call after every device scan. Returns the keys of the devices to show the card for now.</summary>
    /// <param name="present">The connected devices, and whether each one's battery is known (or known to be unreadable).</param>
    /// <param name="canShow">False while a pop-up would be in the way.</param>
    /// <param name="nowUtc">The current time.</param>
    public IReadOnlyList<string> Update(IReadOnlyCollection<(string Key, bool BatteryKnown)> present, bool canShow, DateTime nowUtc)
    {
        var keys = new HashSet<string>(present.Select(d => d.Key), StringComparer.OrdinalIgnoreCase);
        if (known is not null)
        {
            foreach (string gone in pending.Keys.Where(k => !keys.Contains(k)).ToList())
            {
                pending.Remove(gone);
            }

            foreach (string added in keys.Where(k => !known.Contains(k)))
            {
                pending[added] = nowUtc;
            }
        }

        known = keys;
        WaitingForBattery = false;
        var show = new List<string>();
        foreach ((string key, bool batteryKnown) in present)
        {
            if (!pending.TryGetValue(key, out DateTime since))
            {
                continue;
            }

            TimeSpan age = nowUtc - since;
            if (age > Expiry)
            {
                pending.Remove(key);
            }
            else if (!batteryKnown && age < BatteryWait)
            {
                WaitingForBattery = true;
            }
            else if (canShow)
            {
                pending.Remove(key);
                show.Add(key);
            }
        }

        return show;
    }
}

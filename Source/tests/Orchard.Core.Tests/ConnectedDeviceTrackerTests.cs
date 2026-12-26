using Orchard.Core.Battery;

namespace Orchard.Core.Tests;

public class ConnectedDeviceTrackerTests
{
    private static readonly DateTime Start = new(2026, 12, 26, 5, 0, 0, DateTimeKind.Utc);
    private readonly ConnectedDeviceTracker tracker = new();

    [Fact]
    public void DevicesThatWereThereAtTheStartShowNothing()
    {
        Assert.Empty(Scan(0, ("kb", true)));
        Assert.Empty(Scan(300, ("kb", true)));
    }

    [Fact]
    public void ShowsOnceEachTimeADeviceConnects()
    {
        Assert.Empty(Scan(0));
        Assert.Equal(["kb"], Scan(10, ("kb", true)));
        Assert.Empty(Scan(20, ("kb", true)));
        Assert.Empty(Scan(30));
        Assert.Equal(["kb"], Scan(40, ("kb", true)));
        Assert.Equal(["mouse"], Scan(50, ("kb", true), ("mouse", true)));
    }

    [Fact]
    public void WaitsForTheFirstBatteryReading()
    {
        Scan(0);
        Assert.Empty(Scan(10, ("kb", false)));
        Assert.True(tracker.WaitingForBattery);
        Assert.Equal(["kb"], Scan(12, ("kb", true)));
        Assert.False(tracker.WaitingForBattery);
    }

    [Fact]
    public void ShowsWithoutABatteryWhenNoReadingComes()
    {
        Scan(0);
        Assert.Empty(Scan(10, ("kb", false)));
        Assert.Equal(["kb"], Scan(16, ("kb", false)));
        Assert.False(tracker.WaitingForBattery);
        Assert.Empty(Scan(18, ("kb", false)));
        Assert.False(tracker.WaitingForBattery);
    }

    [Fact]
    public void HoldsTheCardBackWhileThePcIsLockedButNotForLong()
    {
        Scan(0);
        Assert.Empty(Scan(false, 10, ("kb", true)));
        Assert.False(tracker.WaitingForBattery);
        Assert.Equal(["kb"], Scan(60, ("kb", true)));

        Scan(70);
        Assert.Empty(Scan(false, 80, ("kb", true)));
        Assert.Empty(Scan(500, ("kb", true)));
        Assert.Empty(Scan(510, ("kb", true)));
    }

    [Fact]
    public void ADeviceThatLeavesAgainIsForgotten()
    {
        Scan(0);
        Assert.Empty(Scan(10, ("kb", false)));
        Assert.Empty(Scan(12));
        Assert.False(tracker.WaitingForBattery);
        Assert.Empty(Scan(30, ("kb", false)));
        Assert.True(tracker.WaitingForBattery);
    }

    private IReadOnlyList<string> Scan(int seconds, params (string Key, bool BatteryKnown)[] devices) => Scan(true, seconds, devices);

    private IReadOnlyList<string> Scan(bool canShow, int seconds, params (string Key, bool BatteryKnown)[] devices) =>
        tracker.Update(devices, canShow, Start.AddSeconds(seconds));
}

using Orchard.Core.Drivers;
using Orchard.Core.Input;
using Orchard.Core.Settings;
using static Orchard.Core.Input.VirtualKeys;

namespace Orchard.Core.Tests;

/// <summary>The lock key locks the PC. The globe key driver sends it as Delete; Orchard turns that Delete into the lock.</summary>
public class LockPcTests
{
    private static KeyRemapEngine Engine(LockKeyBehavior lockKey = LockKeyBehavior.LockPc, bool deleteIsLockKey = true) =>
        new(new KeyboardSettings { LockKey = lockKey }) { DeleteIsLockKey = deleteIsLockKey };

    [Fact]
    public void LocksOnceOnRelease_AndSendsNoKey()
    {
        KeyRemapEngine e = Engine();
        RemapResult down = e.Process(KeyInput.Down(Delete), KeySource.Apple);
        RemapResult repeat = e.Process(KeyInput.Down(Delete), KeySource.Apple);
        RemapResult up = e.Process(KeyInput.Up(Delete), KeySource.Apple);

        Assert.All(new[] { down, repeat, up }, r => Assert.True(r.Suppress && r.Keys.Count == 0));
        Assert.Empty(down.Actions);
        Assert.Empty(repeat.Actions);
        Assert.Equal([MacAction.LockPc], up.Actions);
        Assert.False(e.HoldsAnything);
    }

    [Fact]
    public void AReleaseTheGuardMakesUp_DoesNotLock_NorDoesTheLateKeyUp()
    {
        KeyRemapEngine e = Engine();
        e.Process(KeyInput.Down(Delete), KeySource.Apple);
        Assert.Empty(e.ReleaseMissed([Delete]));
        Assert.Empty(e.Process(KeyInput.Up(Delete), KeySource.Apple).Actions);
    }

    [Theory]
    [InlineData(LockKeyBehavior.LockPc, false, KeySource.Apple)]  // a real Delete key (numeric keypad models, no driver)
    [InlineData(LockKeyBehavior.LockPc, true, KeySource.Other)]   // the laptop's own Delete key
    [InlineData(LockKeyBehavior.Delete, true, KeySource.Apple)]   // the lock key set to Delete
    public void OtherDeletesNeverLock(LockKeyBehavior lockKey, bool deleteIsLockKey, KeySource source)
    {
        KeyRemapEngine e = Engine(lockKey, deleteIsLockKey);
        Assert.Equal("pass", e.Process(KeyInput.Down(Delete), source).ToString());
        Assert.Equal("pass", e.Process(KeyInput.Up(Delete), source).ToString());
    }

    [Fact]
    public void FnBackspaceIsStillDelete()
    {
        KeyRemapEngine e = Engine();
        e.SetFn(true);
        RemapResult r = e.Process(KeyInput.Down(Back), KeySource.Apple);
        Assert.Contains(r.Keys, k => k.Vk == Delete && !k.IsUp);
        Assert.Empty(r.Actions);
        Assert.Empty(e.Process(KeyInput.Up(Back), KeySource.Apple).Actions);
    }

    [Fact]
    public void DisabledRemapping_PassesDeleteThrough()
    {
        var e = new KeyRemapEngine(new KeyboardSettings { Enabled = false }) { DeleteIsLockKey = true };
        Assert.Equal("pass", e.Process(KeyInput.Down(Delete), KeySource.Apple).ToString());
    }

    [Fact]
    public void LockKeyFromAReadableReport_LocksOnRelease()
    {
        KeyRemapEngine e = Engine();
        Assert.True(e.LockKey(true).IsPassThrough);
        Assert.Equal([MacAction.LockPc], e.LockKey(false).Actions);
        Assert.Empty(e.LockKey(false).Actions);
    }

    [Fact]
    public void TheDriverIsToldDelete_AndLockPcIsTheDefault()
    {
        Assert.Equal("Delete", KeyboardDriverSettings.ToRegistryString(LockKeyBehavior.LockPc));
        Assert.Equal(LockKeyBehavior.LockPc, new OrchardSettings().Keyboard.LockKey);
        var s = new OrchardSettings();
        Assert.Equal(LockKeyBehavior.LockPc, SettingsStore.Deserialize(SettingsStore.Serialize(s)).Keyboard.LockKey);
    }

    [Theory]
    [InlineData("029C")]
    [InlineData("029A")]
    [InlineData("029F")]
    public void The2021KeyboardsAreListed(string pid)
    {
        Assert.Contains($@"USB\VID_05AC&PID_{pid}&MI_01", KeyboardDriverSettings.HardwareIds);
        Assert.Contains(KeyboardDriverSettings.BluetoothHardwareIds, id => id.EndsWith($"PID&{pid}&Col01", StringComparison.Ordinal));
    }
}

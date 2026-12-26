using Orchard.Core.Input;
using Orchard.Core.Settings;
using static Orchard.Core.Input.VirtualKeys;

namespace Orchard.Core.Tests;

/// <summary>
/// The first key on the Apple keyboard after typing on another one (a laptop's own). Windows runs the hook first and
/// reports the keyboard through Raw Input only afterwards, and not at all for a key the hook swallows, so the hook has to
/// guess, and it guesses the keyboard typed on last. Seen on a laptop on 26 December 2026: the first of three F1 presses
/// reached Windows as F1, and Command + Tab opened Task View (Windows + Tab).
/// </summary>
public class KeyboardSwitchTests
{
    private const nint Apple = 0x1111;
    private const nint Laptop = 0x2222;

    [Fact]
    public void CommandTab_RightAfterTheLaptopKeyboard_IsAltTab()
    {
        var pc = new Pc();
        pc.Tap(Laptop, 'A');
        pc.Seen.Clear();

        pc.Down(Apple, LWin);
        pc.Down(Apple, Tab);
        pc.Up(Apple, Tab);
        pc.Up(Apple, LWin);

        Assert.DoesNotContain("LWin+Tab", pc.TabsWith);
        Assert.Equal(["LAlt+Tab"], pc.TabsWith);
        Assert.False(pc.OpensStart);
        Assert.Empty(pc.WindowsHolds);
    }

    [Fact]
    public void CommandTab_TabInTheHookBeforeTheRawEventIsRead_IsAltTab()
    {
        // Raw Input for Command is still queued when Tab reaches the hook: the hook reads it there, before deciding on Tab.
        var pc = new Pc { ReadRawOnlyInTheHook = true };
        pc.Tap(Laptop, 'A');
        pc.Down(Laptop, Shift);
        pc.Up(Laptop, Shift);

        pc.Down(Apple, LWin);
        pc.Down(Apple, Tab);
        pc.Up(Apple, Tab);
        pc.Up(Apple, LWin);
        pc.ReadRaw();

        Assert.Equal(["LAlt+Tab"], pc.TabsWith);
        Assert.Empty(pc.WindowsHolds);
    }

    [Fact]
    public void CommandC_RightAfterTheLaptopKeyboard_IsControlC()
    {
        var pc = new Pc();
        pc.Tap(Laptop, 'A');
        pc.Seen.Clear();

        pc.Down(Apple, LWin);
        pc.Tap(Apple, 'C');
        pc.Up(Apple, LWin);

        Assert.Equal("LWin↓ Mask↓ Mask↑ LWin↑ LCtrl↓ C↓ C↑ LCtrl↑", pc.SeenText);
        Assert.Empty(pc.WindowsHolds);
    }

    [Fact]
    public void F1_ThreePressesAfterTheLaptopKeyboard_ChangeTheBrightnessThreeTimes()
    {
        var pc = new Pc();
        pc.Tap(Laptop, 'A');
        pc.Tap(Apple, F1);
        pc.Tap(Apple, F1);
        pc.Tap(Apple, F1);

        Assert.Equal([MacAction.BrightnessDown, MacAction.BrightnessDown, MacAction.BrightnessDown], pc.Actions);
        Assert.Equal(1, pc.Seen.Count(k => k == KeyOutput.Down(F1))); // the first one is already on its way to Windows
        Assert.Empty(pc.WindowsHolds);
    }

    [Fact]
    public void FirstKeyOfAll_IsCorrectedToo()
    {
        var pc = new Pc(); // Orchard just started: no keyboard typed on yet
        pc.Tap(Apple, F2);
        Assert.Equal([MacAction.BrightnessUp], pc.Actions);
        Assert.Empty(pc.WindowsHolds);
    }

    [Fact]
    public void TheLaptopKeyboard_IsLeftAlone()
    {
        var pc = new Pc();
        pc.Tap(Laptop, 'A');
        pc.Seen.Clear();
        pc.Tap(Laptop, F1);
        pc.Down(Laptop, LWin);
        pc.Tap(Laptop, 'E');
        pc.Up(Laptop, LWin);

        Assert.Equal("F1↓ F1↑ LWin↓ E↓ E↑ LWin↑", pc.SeenText);
        Assert.Empty(pc.Actions);
    }

    [Fact]
    public void PlainLetters_AreNeverSentTwice()
    {
        var pc = new Pc();
        pc.Tap(Laptop, 'A');
        pc.Seen.Clear();
        pc.Tap(Apple, 'E');
        pc.Tap(Apple, 'C');
        Assert.Equal("E↓ E↑ C↓ C↑", pc.SeenText);
    }

    [Fact]
    public void KeyAlreadyReleasedWhenTheKeyboardIsKnown_IsLeftAlone()
    {
        // Down and up again before Raw Input is read: nothing is held, so nothing may be pressed for it.
        var pc = new Pc { ReadRawOnlyInTheHook = true, DrainInHook = false };
        pc.Tap(Laptop, 'A');
        pc.ReadRaw();
        pc.Seen.Clear();
        pc.Tap(Apple, LWin);
        pc.ReadRaw();

        Assert.Equal("LWin↓ LWin↑", pc.SeenText);
        Assert.Empty(pc.WindowsHolds);
    }

    [Fact]
    public void Paused_CorrectsNothing()
    {
        var pc = new Pc { Paused = true };
        pc.Tap(Laptop, 'A');
        pc.Tap(Apple, F1);
        Assert.Empty(pc.Actions);
        Assert.Empty(pc.WindowsHolds);
    }

    [Fact]
    public void LongUse_SwitchingKeyboardsAllTheTime_NeverTaskView_NothingStuck()
    {
        var random = new Random(26);
        for (int round = 0; round < 2_000; round++)
        {
            var pc = new Pc { ReadRawOnlyInTheHook = random.Next(2) == 0 };
            for (int i = 0; i < 6; i++)
            {
                if (random.Next(2) == 0)
                {
                    pc.Tap(Laptop, 'A');
                }

                pc.Down(Apple, LWin);
                for (int tabs = random.Next(1, 4); tabs > 0; tabs--)
                {
                    pc.Tap(Apple, Tab);
                }

                pc.Up(Apple, LWin);
            }

            pc.ReadRaw();
            Assert.DoesNotContain(pc.TabsWith, t => t.Contains("LWin", StringComparison.Ordinal));
            Assert.All(pc.TabsWith, t => Assert.Equal("LAlt+Tab", t));
            Assert.Empty(pc.WindowsHolds);
        }
    }

    /// <summary>
    /// Windows with two keyboards: a key goes through the hook, then (only if the hook let it through) reaches Windows and
    /// Raw Input. Orchard's own keys join the queue behind the key in the hook.
    /// </summary>
    private sealed class Pc
    {
        private readonly KeyHookProcessor processor;
        private readonly List<RawKeyEvent> unread = [];
        private long now = 1_000;

        public Pc()
        {
            processor = new KeyHookProcessor(
                new KeyRemapEngine(new KeyboardSettings { ModifierLayout = ModifierLayout.SwapCommandControl }),
                new KeyDeviceCorrelator(),
                new StuckKeyGuard(),
                d => d == Apple ? KeySource.Apple : KeySource.Other,
                WindowsHolds.Contains);
        }

        /// <summary>The message loop is busy: Raw Input is read when the hook runs next (or by <see cref="ReadRaw"/>).</summary>
        public bool ReadRawOnlyInTheHook { get; init; }

        public bool DrainInHook { get; init; } = true;

        public bool Paused { get; init; }

        public List<KeyOutput> Seen { get; } = [];

        public List<MacAction> Actions { get; } = [];

        public HashSet<ushort> WindowsHolds { get; } = [];

        /// <summary>Each Tab Windows got, with the modifiers it held then.</summary>
        public List<string> TabsWith { get; } = [];

        public string SeenText => string.Join(" ", Seen);

        public bool OpensStart => Enumerable.Range(0, Math.Max(0, Seen.Count - 1))
            .Any(i => Seen[i] == KeyOutput.Down(LWin) && Seen[i + 1] == KeyOutput.Up(LWin));

        public void Tap(nint device, ushort vk)
        {
            Down(device, vk);
            Up(device, vk);
        }

        public void Down(nint device, ushort vk) => Type(device, vk, up: false);

        public void Up(nint device, ushort vk) => Type(device, vk, up: true);

        public void ReadRaw()
        {
            var results = new List<RemapResult>();
            foreach (RawKeyEvent raw in unread)
            {
                results.Add(processor.OnRaw(raw, correct: !Paused));
            }

            unread.Clear();
            foreach (RemapResult r in results)
            {
                Send(r.Keys);
                Actions.AddRange(r.Actions);
            }
        }

        private void Type(nint device, ushort vk, bool up)
        {
            now += 40;
            var input = new KeyInput(vk, Scan(vk), up);
            if (Paused)
            {
                processor.OnHookWhilePaused(input, now);
                Pass(new KeyOutput(vk, up));
                unread.Add(Raw(device, vk, up));
                ReadRaw();
                return;
            }

            if (DrainInHook)
            {
                ReadRawInHook();
            }

            HookOutcome outcome = processor.OnHook(input, now);
            Assert.Empty(outcome.Released);
            processor.OnSent(outcome.Result.Keys.Count, now);
            if (!outcome.Result.Suppress)
            {
                Pass(new KeyOutput(vk, up));
                unread.Add(Raw(device, vk, up)); // a swallowed key never gets this far
            }

            Deliver(waiting);
            waiting.Clear();
            Deliver(outcome.Result.Keys);
            Actions.AddRange(outcome.Result.Actions);
            processor.OnAnswered(input, late: false);
            if (!ReadRawOnlyInTheHook)
            {
                ReadRaw();
            }
        }

        // Keys sent from inside the hook wait until the key in the hook is done.
        private readonly List<KeyOutput> waiting = [];

        private void ReadRawInHook()
        {
            foreach (RawKeyEvent raw in unread)
            {
                RemapResult r = processor.OnRaw(raw, correct: true);
                processor.OnSent(r.Keys.Count, now);
                waiting.AddRange(r.Keys);
                Actions.AddRange(r.Actions);
            }

            unread.Clear();
        }

        private void Send(IReadOnlyList<KeyOutput> keys)
        {
            processor.OnSent(keys.Count, now);
            Deliver(keys);
        }

        private void Deliver(IReadOnlyList<KeyOutput> keys)
        {
            foreach (KeyOutput k in keys)
            {
                HookOutcome back = processor.OnHook(new KeyInput(k.Vk, Scan(k.Vk), k.IsUp, true, KeyInput.OrchardSignature), now);
                Assert.False(back.Result.Suppress);
                processor.OnRaw(new RawKeyEvent(0, Scan(k.Vk), k.Vk, k.IsUp, now), correct: true); // injected: no device
                Pass(k);
            }
        }

        private void Pass(KeyOutput k)
        {
            Seen.Add(k);
            if (k.IsUp)
            {
                WindowsHolds.Remove(k.Vk);
                return;
            }

            if (k.Vk == Tab)
            {
                TabsWith.Add(string.Concat(WindowsHolds.Where(IsModifier).Order().Select(m => VirtualKeys.Name(m) + "+")) + "Tab");
            }

            if (k.Vk != MenuMask)
            {
                WindowsHolds.Add(k.Vk);
            }
        }

        private RawKeyEvent Raw(nint device, ushort vk, bool up) => new(device, Scan(vk), vk, up, now) { E0 = vk == LWin };

        private static ushort Scan(ushort vk) => vk switch
        {
            LWin => 0x5B,
            Tab => 0x0F,
            F1 => 0x3B,
            F2 => 0x3C,
            Shift => 0x2A,
            'A' => 0x1E,
            'C' => 0x2E,
            'E' => 0x12,
            _ => 0,
        };
    }
}

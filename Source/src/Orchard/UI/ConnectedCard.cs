using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Threading;
using Orchard.Platform;

namespace Orchard.UI;

/// <summary>
/// The small card that appears by the tray for a few seconds when a keyboard, trackpad or mouse connects, with its
/// battery level. It never takes the keyboard from the window you work in, stays while the pointer is on it, and a
/// click closes it.
/// </summary>
internal sealed class ConnectedCard : TrayCard
{
    private static readonly TimeSpan ShowTime = TimeSpan.FromSeconds(5);

    private readonly StackPanel rows = new() { Width = 352, Margin = new Thickness(0, 2, 0, 2) };
    private readonly DispatcherTimer timer = new() { Interval = ShowTime };

    public ConnectedCard()
        : base("Orchard device connected")
    {
        CardContent = rows;
        timer.Tick += (_, _) => Dismiss();
        MouseEnter += (_, _) => timer.Stop();
        MouseLeave += (_, _) =>
        {
            if (IsVisible)
            {
                timer.Start();
            }
        };
        MouseLeftButtonUp += (_, _) => Dismiss();
        Closed += (_, _) => timer.Stop();
    }

    /// <summary>Show the card by the tray for the devices that just connected, without taking the focus.</summary>
    public void ShowFor(IReadOnlyList<AppleDevice> devices, int lowBatteryPercent)
    {
        Dismiss();
        SetDevices(devices, lowBatteryPercent);
        ShowAgainstTaskbar(TrayArea(), activate: false);
        timer.Start();
    }

    /// <summary>UI preview only: fill the card without placing it by the tray.</summary>
    public void SetDevices(IReadOnlyList<AppleDevice> devices, int lowBatteryPercent)
    {
        rows.Children.Clear();
        foreach (AppleDevice d in devices)
        {
            rows.Children.Add(BatteryFlyout.DeviceRow(d, lowBatteryPercent, justConnected: true));
        }

        AutomationProperties.SetName(this, string.Join(", ", devices.Select(d => d.Name)) + " connected");
    }

    public void Dismiss()
    {
        timer.Stop();
        if (IsVisible)
        {
            HideCard();
        }
    }
}

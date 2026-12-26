using System.Runtime.InteropServices;

namespace Orchard.Platform;

/// <summary>
/// Whether the window in front runs as administrator. Windows keeps key events in such a window from the keyboard hook
/// of an app that does not ("Also work in admin windows" starts Orchard as administrator for this).
/// </summary>
internal static class ForegroundWindow
{
    private const uint ProcessQueryLimitedInformation = 0x1000;
    private const uint TokenQuery = 0x0008;
    private const int TokenElevation = 20;
    private const int ErrorAccessDenied = 5;

    /// <summary>True or false, or null when it cannot be told (no window in front, or it just closed).</summary>
    public static bool? RunsAsAdmin()
    {
        nint window = GetForegroundWindow();
        if (window == 0 || GetWindowThreadProcessId(window, out uint pid) == 0)
        {
            return null;
        }

        nint process = OpenProcess(ProcessQueryLimitedInformation, false, pid);
        if (process == 0)
        {
            return Marshal.GetLastPInvokeError() == ErrorAccessDenied ? true : null;
        }

        try
        {
            if (!OpenProcessToken(process, TokenQuery, out nint token))
            {
                // Windows does not let an app without administrator rights read the token of one that has them.
                return Marshal.GetLastPInvokeError() == ErrorAccessDenied ? true : null;
            }

            try
            {
                return GetTokenInformation(token, TokenElevation, out int elevated, sizeof(int), out _) ? elevated != 0 : null;
            }
            finally
            {
                CloseHandle(token);
            }
        }
        finally
        {
            CloseHandle(process);
        }
    }

    [DllImport("user32.dll")]
    private static extern nint GetForegroundWindow();

    [DllImport("user32.dll", SetLastError = true)]
    private static extern uint GetWindowThreadProcessId(nint hWnd, out uint processId);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern nint OpenProcess(uint access, [MarshalAs(UnmanagedType.Bool)] bool inherit, uint processId);

    [DllImport("advapi32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool OpenProcessToken(nint process, uint access, out nint token);

    [DllImport("advapi32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetTokenInformation(nint token, int infoClass, out int info, int length, out int returned);

    [DllImport("kernel32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool CloseHandle(nint handle);
}

using System.Diagnostics;
using System.Reflection.Metadata;
using System.Runtime.InteropServices;

namespace AppUsageTracker.Windows;

public static class Windows32
{
    public static string? GetActiveAppName()
    {
        var hWnd = GetForegroundWindow();
        if (hWnd == IntPtr.Zero) return null;

        _ = GetWindowThreadProcessId(hWnd, out var pid);
        if (pid == 0) return null;

        try
        {
            var p = Process.GetProcessById((int)pid);
            return p.ProcessName;
        }
        catch
        {
        return null;
        }
    }

    public static uint GetIdleSeconds()
    {
        return 0;
    }

    [DllImport("user32.dll")] private static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);
}
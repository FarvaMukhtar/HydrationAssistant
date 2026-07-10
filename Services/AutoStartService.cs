using System.Diagnostics;
using Microsoft.Win32;

namespace HydrationAssistant.Services
{
    /// <summary>
    /// Launches the app at Windows logon via the per-user Run key (no admin needed).
    /// </summary>
    public sealed class AutoStartService : IAutoStartService
    {
        private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string ValueName = "HydrationAssistant";

        public bool IsEnabled()
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: false);
                return key?.GetValue(ValueName) is not null;
            }
            catch
            {
                return false;
            }
        }

        public void SetEnabled(bool enabled)
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: true)
                                ?? Registry.CurrentUser.CreateSubKey(RunKeyPath);
                if (key is null)
                {
                    return;
                }

                if (enabled)
                {
                    var exe = Process.GetCurrentProcess().MainModule?.FileName
                              ?? Environment.ProcessPath
                              ?? string.Empty;
                    if (!string.IsNullOrEmpty(exe))
                    {
                        key.SetValue(ValueName, $"\"{exe}\" --autostart");
                    }
                }
                else
                {
                    key.DeleteValue(ValueName, throwOnMissingValue: false);
                }
            }
            catch
            {
                // Best effort.
            }
        }
    }
}

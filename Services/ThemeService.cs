using System.Windows;
using Microsoft.Win32;
using HydrationAssistant.Models;

namespace HydrationAssistant.Services
{
    public sealed class ThemeService : IThemeService
    {
        public void Apply(AppTheme theme)
        {
            bool dark = theme switch
            {
                AppTheme.Dark => true,
                AppTheme.Light => false,
                _ => IsWindowsInDarkMode()
            };

            var source = new Uri(
                dark ? "Themes/Dark.xaml" : "Themes/Light.xaml",
                UriKind.Relative);

            var app = System.Windows.Application.Current;
            if (app is null)
            {
                return;
            }

            var dicts = app.Resources.MergedDictionaries;

            // Keep only the theme dictionary swappable; rebuild the list deterministically.
            dicts.Clear();
            dicts.Add(new ResourceDictionary { Source = source });
        }

        public static bool IsWindowsInDarkMode()
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(
                    @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
                var value = key?.GetValue("AppsUseLightTheme");
                if (value is int i)
                {
                    return i == 0; // 0 = dark, 1 = light
                }
            }
            catch
            {
                // ignore
            }
            return false;
        }
    }
}

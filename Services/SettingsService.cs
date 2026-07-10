using System.IO;
using System.Text.Json;
using HydrationAssistant.Models;

namespace HydrationAssistant.Services
{
    public sealed class SettingsService : ISettingsService
    {
        private readonly string _path;
        private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

        public AppSettings Current { get; private set; }

        public event EventHandler? IntervalChanged;
        public event EventHandler? ThemeChanged;

        public SettingsService(string appDataDir)
        {
            Directory.CreateDirectory(appDataDir);
            _path = Path.Combine(appDataDir, "settings.json");
            Current = Load();
        }

        private AppSettings Load()
        {
            try
            {
                if (File.Exists(_path))
                {
                    var json = File.ReadAllText(_path);
                    var loaded = JsonSerializer.Deserialize<AppSettings>(json);
                    if (loaded is not null)
                    {
                        return Normalize(loaded);
                    }
                }
            }
            catch
            {
                // Corrupt file -> fall back to defaults.
            }

            return new AppSettings();
        }

        private static AppSettings Normalize(AppSettings s)
        {
            int[] allowed = { 30, 45, 60, 120 };
            if (Array.IndexOf(allowed, s.IntervalMinutes) < 0)
            {
                s.IntervalMinutes = 60;
            }
            return s;
        }

        public void Save()
        {
            try
            {
                File.WriteAllText(_path, JsonSerializer.Serialize(Current, JsonOptions));
            }
            catch
            {
                // Best effort; ignore disk errors.
            }
        }

        public void Update(Action<AppSettings> mutator)
        {
            int oldInterval = Current.IntervalMinutes;
            AppTheme oldTheme = Current.Theme;

            mutator(Current);
            Normalize(Current);
            Save();

            if (Current.IntervalMinutes != oldInterval)
            {
                IntervalChanged?.Invoke(this, EventArgs.Empty);
            }

            if (Current.Theme != oldTheme)
            {
                ThemeChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }
}

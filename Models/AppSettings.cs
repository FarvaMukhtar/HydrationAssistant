namespace HydrationAssistant.Models
{
    /// <summary>Persisted user preferences (serialized to settings.json in %AppData%).</summary>
    public sealed class AppSettings
    {
        /// <summary>Reminder interval in minutes. Allowed: 30, 45, 60, 120.</summary>
        public int IntervalMinutes { get; set; } = 60;

        public AppTheme Theme { get; set; } = AppTheme.System;

        public bool StartWithWindows { get; set; } = true;

        public bool SoundEnabled { get; set; } = true;
    }
}

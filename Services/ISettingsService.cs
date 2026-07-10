using HydrationAssistant.Models;

namespace HydrationAssistant.Services
{
    public interface ISettingsService
    {
        AppSettings Current { get; }

        event EventHandler? IntervalChanged;
        event EventHandler? ThemeChanged;

        void Save();
        void Update(Action<AppSettings> mutator);
    }
}

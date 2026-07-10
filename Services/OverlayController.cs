using System.Windows;
using HydrationAssistant.ViewModels;
using HydrationAssistant.Views;

namespace HydrationAssistant.Services
{
    /// <summary>
    /// Creates and shows the reminder overlay. Lives in the app layer because it needs WPF
    /// windows; ViewModels stay UI-free and only talk to this via the interface.
    /// </summary>
    public sealed class OverlayController : IOverlayController
    {
        private readonly IHistoryService _history;
        private readonly ISettingsService _settings;
        private ReminderWindow? _current;

        public OverlayController(IHistoryService history, ISettingsService settings)
        {
            _history = history;
            _settings = settings;
        }

        public void ShowReminder()
        {
            var app = Application.Current;
            if (app is null)
            {
                return;
            }

            app.Dispatcher.Invoke(() =>
            {
                // Don't stack multiple characters.
                if (_current is { IsVisible: true })
                {
                    return;
                }

                var vm = new ReminderViewModel(_history, _settings);
                _current = new ReminderWindow(vm);
                _current.Closed += (_, _) => _current = null;
                _current.PlayReminder();
            });
        }
    }
}

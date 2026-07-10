using System.Collections.ObjectModel;
using System.Windows.Input;
using HydrationAssistant.Models;
using HydrationAssistant.Mvvm;
using HydrationAssistant.Services;

namespace HydrationAssistant.ViewModels
{
    public sealed class IntervalOption
    {
        public IntervalOption(string label, int minutes)
        {
            Label = label;
            Minutes = minutes;
        }

        public string Label { get; }
        public int Minutes { get; }
    }

    public sealed class SettingsViewModel : ObservableObject
    {
        private readonly ISettingsService _settings;
        private readonly IThemeService _theme;
        private readonly IAutoStartService _autoStart;

        private IntervalOption _selectedInterval;
        private AppTheme _selectedTheme;
        private bool _startWithWindows;
        private bool _soundEnabled;
        private string _statusText = string.Empty;

        /// <summary>Raised so the view can close itself.</summary>
        public event EventHandler? CloseRequested;

        public SettingsViewModel(ISettingsService settings, IThemeService theme, IAutoStartService autoStart)
        {
            _settings = settings;
            _theme = theme;
            _autoStart = autoStart;

            IntervalOptions = new ObservableCollection<IntervalOption>
            {
                new("Every 30 minutes", 30),
                new("Every 45 minutes", 45),
                new("Every 1 hour", 60),
                new("Every 2 hours", 120),
            };

            ThemeOptions = new ObservableCollection<AppTheme>
            {
                AppTheme.System, AppTheme.Light, AppTheme.Dark
            };

            var current = _settings.Current;
            _selectedInterval = FindInterval(current.IntervalMinutes);
            _selectedTheme = current.Theme;
            _startWithWindows = _autoStart.IsEnabled();
            _soundEnabled = current.SoundEnabled;

            SaveCommand = new RelayCommand(Save);
            CancelCommand = new RelayCommand(() => CloseRequested?.Invoke(this, EventArgs.Empty));
        }

        public ObservableCollection<IntervalOption> IntervalOptions { get; }
        public ObservableCollection<AppTheme> ThemeOptions { get; }

        public IntervalOption SelectedInterval
        {
            get => _selectedInterval;
            set => SetProperty(ref _selectedInterval, value);
        }

        public AppTheme SelectedTheme
        {
            get => _selectedTheme;
            set
            {
                if (SetProperty(ref _selectedTheme, value))
                {
                    _theme.Apply(value); // live preview
                }
            }
        }

        public bool StartWithWindows
        {
            get => _startWithWindows;
            set => SetProperty(ref _startWithWindows, value);
        }

        public bool SoundEnabled
        {
            get => _soundEnabled;
            set => SetProperty(ref _soundEnabled, value);
        }

        public string StatusText
        {
            get => _statusText;
            private set => SetProperty(ref _statusText, value);
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        private IntervalOption FindInterval(int minutes)
        {
            foreach (var o in IntervalOptions)
            {
                if (o.Minutes == minutes)
                {
                    return o;
                }
            }
            return IntervalOptions[2]; // default 1 hour
        }

        private void Save()
        {
            _settings.Update(s =>
            {
                s.IntervalMinutes = SelectedInterval.Minutes;
                s.Theme = SelectedTheme;
                s.SoundEnabled = SoundEnabled;
                s.StartWithWindows = StartWithWindows;
            });

            _autoStart.SetEnabled(StartWithWindows);
            _theme.Apply(SelectedTheme);

            StatusText = "Saved.";
            CloseRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}

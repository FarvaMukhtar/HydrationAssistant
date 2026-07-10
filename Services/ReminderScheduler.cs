using System.Windows;
using System.Windows.Threading;
using Microsoft.Win32;

namespace HydrationAssistant.Services
{
    /// <summary>
    /// Fires <see cref="ReminderDue"/> every configured interval. Keeps running while the
    /// app is minimized to the tray (requirement 8), and catches up after the machine wakes
    /// from sleep if a reminder was missed.
    /// </summary>
    public sealed class ReminderScheduler : IReminderScheduler, IDisposable
    {
        private readonly ISettingsService _settings;
        private readonly DispatcherTimer _timer;
        private DateTime _lastFired = DateTime.Now;

        public event EventHandler? ReminderDue;

        public ReminderScheduler(ISettingsService settings)
        {
            _settings = settings;
            _timer = new DispatcherTimer(DispatcherPriority.Background);
            _timer.Tick += OnTick;
            _settings.IntervalChanged += (_, _) => ApplyInterval();
            SystemEvents.PowerModeChanged += OnPowerModeChanged;
        }

        public void Start()
        {
            ApplyInterval();
            _lastFired = DateTime.Now;
            _timer.Start();
        }

        public void Stop() => _timer.Stop();

        public void ApplyInterval()
        {
            var interval = TimeSpan.FromMinutes(Math.Max(1, _settings.Current.IntervalMinutes));
            _timer.Interval = interval;
        }

        private void OnTick(object? sender, EventArgs e)
        {
            _lastFired = DateTime.Now;
            Raise();
        }

        private void OnPowerModeChanged(object sender, PowerModeChangedEventArgs e)
        {
            if (e.Mode != PowerModes.Resume)
            {
                return;
            }

            // If we slept past an interval, remind soon after wake-up.
            var due = _lastFired.AddMinutes(_settings.Current.IntervalMinutes);
            if (DateTime.Now >= due)
            {
                _lastFired = DateTime.Now;
                System.Windows.Application.Current?.Dispatcher.BeginInvoke(new Action(Raise));
            }
        }

        private void Raise() => ReminderDue?.Invoke(this, EventArgs.Empty);

        public void Dispose()
        {
            SystemEvents.PowerModeChanged -= OnPowerModeChanged;
            _timer.Stop();
        }
    }
}

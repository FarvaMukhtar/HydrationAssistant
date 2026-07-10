using System.IO;
using System.Windows;
using System.Windows.Threading;
using HydrationAssistant.Services;
using HydrationAssistant.ViewModels;
using HydrationAssistant.Views;
using Drawing = System.Drawing;
using WinForms = System.Windows.Forms;

namespace HydrationAssistant
{
    public partial class App : Application
    {
        private Mutex? _singleInstanceMutex;

        private ISettingsService _settings = null!;
        private IThemeService _theme = null!;
        private IAutoStartService _autoStart = null!;
        private IHistoryService _history = null!;
        private IReminderScheduler _scheduler = null!;
        private IOverlayController _overlay = null!;

        private WinForms.NotifyIcon? _tray;
        private SettingsWindow? _settingsWindow;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // --- Single instance guard ---
            _singleInstanceMutex = new Mutex(true, "HydrationAssistant_SingleInstance", out bool isNew);
            if (!isNew)
            {
                Shutdown();
                return;
            }

            var appDataDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "HydrationAssistant");

            // --- Compose services (lightweight manual DI) ---
            _settings = new SettingsService(appDataDir);
            _theme = new ThemeService();
            _autoStart = new AutoStartService();
            _history = new HistoryService(appDataDir);
            _history.Initialize();
            _overlay = new OverlayController(_history, _settings);
            _scheduler = new ReminderScheduler(_settings);

            // --- Apply theme + keep autostart in sync with the saved preference ---
            _theme.Apply(_settings.Current.Theme);
            _autoStart.SetEnabled(_settings.Current.StartWithWindows);

            // --- Wire scheduler to the overlay ---
            _scheduler.ReminderDue += (_, _) => _overlay.ShowReminder();
            _scheduler.Start();

            CreateTrayIcon();

            // Immediate feedback so the user knows it's running (it's a tray app with no main window).
            _tray?.ShowBalloonTip(
                4000,
                "Hydration Assistant is running",
                "I'll remind you to drink water. Right-click my tray icon for options.",
                WinForms.ToolTipIcon.Info);

            // Show the character once right after launch as a welcome/preview.
            Dispatcher.BeginInvoke(new Action(() => _overlay.ShowReminder()), DispatcherPriority.ApplicationIdle);
        }

        private void CreateTrayIcon()
        {
            var menu = new WinForms.ContextMenuStrip();
            menu.Items.Add("Remind me now", null, (_, _) => _overlay.ShowReminder());
            menu.Items.Add("Settings…", null, (_, _) => OpenSettings());
            menu.Items.Add(new WinForms.ToolStripSeparator());
            menu.Items.Add("Exit", null, (_, _) => ExitApp());

            _tray = new WinForms.NotifyIcon
            {
                Icon = Drawing.SystemIcons.Information,
                Visible = true,
                Text = "Hydration Assistant",
                ContextMenuStrip = menu
            };
            _tray.DoubleClick += (_, _) => OpenSettings();
        }

        private void OpenSettings()
        {
            if (_settingsWindow is { IsVisible: true })
            {
                _settingsWindow.Activate();
                return;
            }

            var vm = new SettingsViewModel(_settings, _theme, _autoStart);
            _settingsWindow = new SettingsWindow(vm);
            _settingsWindow.Closed += (_, _) => _settingsWindow = null;
            _settingsWindow.Show();
            _settingsWindow.Activate();
        }

        private void ExitApp()
        {
            if (_tray is not null)
            {
                _tray.Visible = false;
                _tray.Dispose();
                _tray = null;
            }

            (_scheduler as IDisposable)?.Dispose();
            Shutdown();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _tray?.Dispose();
            _singleInstanceMutex?.Dispose();
            base.OnExit(e);
        }
    }
}

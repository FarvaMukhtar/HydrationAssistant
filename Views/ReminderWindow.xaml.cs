using System.Windows;
using System.Windows.Interop;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using HydrationAssistant.Interop;
using HydrationAssistant.ViewModels;

namespace HydrationAssistant.Views
{
    public partial class ReminderWindow : Window
    {
        private readonly ReminderViewModel _vm;
        private readonly DispatcherTimer _topmostTimer;
        private bool _closing;

        public ReminderWindow(ReminderViewModel vm)
        {
            InitializeComponent();
            _vm = vm;
            DataContext = vm;
            _vm.CloseRequested += OnCloseRequested;

            _topmostTimer = new DispatcherTimer(DispatcherPriority.Background)
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            _topmostTimer.Tick += (_, _) => ReassertTopmost();
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);

            var hwnd = new WindowInteropHelper(this).Handle;
            int ex = NativeMethods.GetWindowLong(hwnd, NativeMethods.GWL_EXSTYLE);
            ex |= NativeMethods.WS_EX_NOACTIVATE   // never steal keyboard focus (req. 7)
                | NativeMethods.WS_EX_TOPMOST      // above everything (req. 6)
                | NativeMethods.WS_EX_TOOLWINDOW;  // hidden from Alt-Tab / taskbar
            NativeMethods.SetWindowLong(hwnd, NativeMethods.GWL_EXSTYLE, ex);

            ReassertTopmost();
            _topmostTimer.Start();
        }

        private void ReassertTopmost()
        {
            var hwnd = new WindowInteropHelper(this).Handle;
            if (hwnd == IntPtr.Zero)
            {
                return;
            }

            NativeMethods.SetWindowPos(
                hwnd, NativeMethods.HWND_TOPMOST, 0, 0, 0, 0,
                NativeMethods.SWP_NOMOVE | NativeMethods.SWP_NOSIZE | NativeMethods.SWP_NOACTIVATE);
        }

        /// <summary>Shows the reminder with a slide-in from the bottom-right corner.</summary>
        public void PlayReminder()
        {
            _vm.Begin();
            Show();
            UpdateLayout();
            PositionBottomRight();
            SlideIn();
        }

        private void PositionBottomRight()
        {
            var wa = SystemParameters.WorkArea;
            Left = wa.Right - ActualWidth;
            Top = wa.Bottom - ActualHeight;
        }

        private void SlideIn()
        {
            // Start off-screen to the right, then walk left into place.
            double offset = ActualWidth + 60;

            Character.BeginWalk();

            var anim = new DoubleAnimation(offset, 0, new Duration(TimeSpan.FromMilliseconds(1700)))
            {
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
            };
            anim.Completed += (_, _) => Character.EndWalk();

            Opacity = 1;
            Slide.BeginAnimation(System.Windows.Media.TranslateTransform.XProperty, anim);
        }

        private void OnCloseRequested(object? sender, EventArgs e)
        {
            if (_closing)
            {
                return;
            }
            _closing = true;

            // Walk back out to the right.
            double offset = ActualWidth + 60;

            Character.BeginWalk();

            var anim = new DoubleAnimation(0, offset, new Duration(TimeSpan.FromMilliseconds(1400)))
            {
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseIn }
            };
            anim.Completed += (_, _) =>
            {
                Character.EndWalk();
                Close();
            };
            Slide.BeginAnimation(System.Windows.Media.TranslateTransform.XProperty, anim);
        }

        protected override void OnClosed(EventArgs e)
        {
            _topmostTimer.Stop();
            _vm.CloseRequested -= OnCloseRequested;
            base.OnClosed(e);
        }
    }
}

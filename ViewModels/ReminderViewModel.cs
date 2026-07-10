using System.Media;
using System.Windows.Input;
using HydrationAssistant.Models;
using HydrationAssistant.Mvvm;
using HydrationAssistant.Services;

namespace HydrationAssistant.ViewModels
{
    public sealed class ReminderViewModel : ObservableObject
    {
        private readonly IHistoryService _history;
        private readonly ISettingsService _settings;
        private DateTime _firedAt;

        private ReminderState _state = ReminderState.Idle;
        private string _message = "💧 Have you drunk water?";
        private bool _showYesNo = true;
        private bool _showConfirm;

        /// <summary>Raised when the character should slide away and the window should close.</summary>
        public event EventHandler? CloseRequested;

        public ReminderViewModel(IHistoryService history, ISettingsService settings)
        {
            _history = history;
            _settings = settings;

            YesCommand = new AsyncRelayCommand(OnYesAsync);
            NoCommand = new AsyncRelayCommand(OnNoAsync);
            ConfirmCommand = new AsyncRelayCommand(OnConfirmAsync);
            SnoozeCommand = new RelayCommand(() => CloseRequested?.Invoke(this, EventArgs.Empty));
        }

        public ReminderState State
        {
            get => _state;
            private set => SetProperty(ref _state, value);
        }

        public string Message
        {
            get => _message;
            private set => SetProperty(ref _message, value);
        }

        public bool ShowYesNo
        {
            get => _showYesNo;
            private set => SetProperty(ref _showYesNo, value);
        }

        public bool ShowConfirm
        {
            get => _showConfirm;
            private set => SetProperty(ref _showConfirm, value);
        }

        public ICommand YesCommand { get; }
        public ICommand NoCommand { get; }
        public ICommand ConfirmCommand { get; }
        public ICommand SnoozeCommand { get; }

        /// <summary>Resets to the initial "asking" state for a fresh reminder.</summary>
        public void Begin()
        {
            _firedAt = DateTime.UtcNow;
            State = ReminderState.Asking;
            Message = "💧 Have you drunk water?";
            ShowYesNo = true;
            ShowConfirm = false;
        }

        private async Task OnYesAsync()
        {
            await SafeLogAsync("Yes");
            State = ReminderState.Happy;
            Message = "Great! Keep yourself hydrated. 😊";
            ShowYesNo = false;
            ShowConfirm = false;
            PlayHappySound();

            await Task.Delay(TimeSpan.FromSeconds(3));
            CloseRequested?.Invoke(this, EventArgs.Empty);
        }

        private async Task OnNoAsync()
        {
            await SafeLogAsync("No");
            State = ReminderState.Nagging;
            Message = "Please drink a glass of water now. 🥛";
            ShowYesNo = false;
            ShowConfirm = true; // wait for the user to confirm
        }

        private async Task OnConfirmAsync()
        {
            await SafeLogAsync("ConfirmedAfterNo");
            State = ReminderState.Happy;
            Message = "Thank you! Stay healthy. 💪";
            ShowConfirm = false;

            await Task.Delay(TimeSpan.FromSeconds(2));
            CloseRequested?.Invoke(this, EventArgs.Empty);
        }

        private async Task SafeLogAsync(string answer)
        {
            try
            {
                await _history.LogAsync(_firedAt, answer);
            }
            catch
            {
                // Never let logging break the UX.
            }
        }

        private void PlayHappySound()
        {
            if (_settings.Current.SoundEnabled)
            {
                try { SystemSounds.Asterisk.Play(); } catch { /* ignore */ }
            }
        }
    }
}

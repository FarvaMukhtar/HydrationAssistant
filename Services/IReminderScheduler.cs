namespace HydrationAssistant.Services
{
    public interface IReminderScheduler
    {
        void Start();
        void Stop();
        void ApplyInterval();

        /// <summary>Raised on the UI thread when it is time to show a reminder.</summary>
        event EventHandler? ReminderDue;
    }
}

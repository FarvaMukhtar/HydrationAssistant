namespace HydrationAssistant.Services
{
    public interface IOverlayController
    {
        /// <summary>Shows the animated reminder (ignored if one is already on screen).</summary>
        void ShowReminder();
    }
}

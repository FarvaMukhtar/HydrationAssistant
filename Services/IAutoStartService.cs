namespace HydrationAssistant.Services
{
    public interface IAutoStartService
    {
        bool IsEnabled();
        void SetEnabled(bool enabled);
    }
}

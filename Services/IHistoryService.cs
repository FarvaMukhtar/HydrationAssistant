using HydrationAssistant.Models;

namespace HydrationAssistant.Services
{
    public interface IHistoryService
    {
        void Initialize();
        Task LogAsync(DateTime firedAt, string answer, string? note = null);
        Task<IReadOnlyList<ReminderRecord>> GetRecentAsync(int limit = 50);
        Task<int> GetTodayCountAsync(string answer);
    }
}

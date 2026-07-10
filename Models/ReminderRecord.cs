namespace HydrationAssistant.Models
{
    /// <summary>A single reminder outcome, stored in SQLite.</summary>
    public sealed class ReminderRecord
    {
        public long Id { get; set; }
        public DateTime FiredAt { get; set; }
        public string Answer { get; set; } = string.Empty; // "Yes" | "No" | "ConfirmedAfterNo"
        public DateTime? RespondedAt { get; set; }
        public string? Note { get; set; }
    }
}

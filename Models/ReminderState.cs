namespace HydrationAssistant.Models
{
    /// <summary>Drives the character's mood/expression and which buttons are visible.</summary>
    public enum ReminderState
    {
        Idle,
        Asking,
        Happy,
        Nagging,
        Confirmed
    }
}

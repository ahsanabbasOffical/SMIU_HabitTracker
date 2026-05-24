namespace SMIU_HabitTracker.Models
{
    public class DashboardViewModel
    {
        public int TotalHabits { get; set; }
        public int CompletedToday { get; set; }
        public int CurrentStreak { get; set; }
        public int LongestStreak { get; set; }
        public double CompletionPercentage { get; set; }
        public List<Habit> Habits { get; set; } = [];
    }
}
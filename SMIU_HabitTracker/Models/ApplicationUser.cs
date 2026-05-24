using Microsoft.AspNetCore.Identity;

namespace SMIU_HabitTracker.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public DateTime JoinDate { get; set; } = DateTime.UtcNow;
        public int TotalStreak { get; set; } = 0;
        public int LongestStreak { get; set; } = 0;
    }
}
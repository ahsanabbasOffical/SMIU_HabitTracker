using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMIU_HabitTracker.Models
{
    public class HabitLog
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int HabitId { get; set; }

        [Required]
        public DateTime LogDate { get; set; }

        public bool IsCompleted { get; set; } = false;

        public string Notes { get; set; } = string.Empty;

        [ForeignKey("HabitId")]
        public virtual Habit? Habit { get; set; }
    }
}
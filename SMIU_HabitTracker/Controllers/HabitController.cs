using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMIU_HabitTracker.Data;
using SMIU_HabitTracker.Models;
using System.Security.Claims;

namespace SMIU_HabitTracker.Controllers
{
    [Authorize]
    public class HabitController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public HabitController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        public async Task<IActionResult> Dashboard()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var user = await _userManager.FindByIdAsync(userId);
            var habits = await _db.Habits
                .Where(h => h.UserId == userId && h.IsActive)
                .ToListAsync();

            var today = DateTime.UtcNow.Date;
            var completedToday = await _db.HabitLogs
                .CountAsync(l => l.Habit != null && l.Habit.UserId == userId && l.LogDate == today && l.IsCompleted);

            var vm = new DashboardViewModel
            {
                TotalHabits = habits.Count,
                CompletedToday = completedToday,
                CurrentStreak = user?.TotalStreak ?? 0,
                LongestStreak = user?.LongestStreak ?? 0,
                CompletionPercentage = habits.Count > 0 ? (double)completedToday / habits.Count * 100 : 0,
                Habits = habits
            };

            return View(vm);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Habit habit)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            habit.UserId = userId;
            habit.CreatedDate = DateTime.UtcNow;

            if (ModelState.IsValid)
            {
                _db.Habits.Add(habit);
                await _db.SaveChangesAsync();
                TempData["Success"] = $"✅ Habit '{habit.Name}' created successfully!";
                return RedirectToAction("Dashboard");
            }

            return View(habit);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Complete(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var habit = await _db.Habits
                .FirstOrDefaultAsync(h => h.Id == id && h.UserId == userId);

            if (habit == null)
            {
                TempData["Error"] = "Habit not found!";
                return RedirectToAction("Dashboard");
            }

            var today = DateTime.UtcNow.Date;
            var existingLog = await _db.HabitLogs
                .FirstOrDefaultAsync(l => l.HabitId == id && l.LogDate == today);

            if (existingLog != null)
            {
                existingLog.IsCompleted = true;
            }
            else
            {
                _db.HabitLogs.Add(new HabitLog
                {
                    HabitId = id,
                    LogDate = today,
                    IsCompleted = true
                });
            }

            await _db.SaveChangesAsync();

            // Update streak
            await UpdateStreak(userId);

            TempData["Success"] = $"🎉 Great job! '{habit.Name}' completed! Keep going!";
            return RedirectToAction("Dashboard");
        }

        private async Task UpdateStreak(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return;

            var today = DateTime.UtcNow.Date;
            var totalHabits = await _db.Habits.CountAsync(h => h.UserId == userId && h.IsActive);
            var completedToday = await _db.HabitLogs
                .CountAsync(l => l.Habit != null && l.Habit.UserId == userId && l.LogDate == today && l.IsCompleted);

            if (totalHabits > 0 && completedToday == totalHabits)
            {
                user.TotalStreak++;
                if (user.TotalStreak > user.LongestStreak)
                {
                    user.LongestStreak = user.TotalStreak;
                }
                await _userManager.UpdateAsync(user);
            }
        }
    }
}
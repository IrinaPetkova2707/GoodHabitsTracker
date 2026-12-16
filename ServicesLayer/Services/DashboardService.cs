using DataLayer;
using ServicesLayer.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewModelsLayer.Dashboard;
using ViewModelsLayer.Habit;
using Microsoft.EntityFrameworkCore;

namespace ServicesLayer.Services
{
    public class DashboardService : IStatisticsService
    {
        private readonly ApplicationDbContext context;

        public DashboardService(ApplicationDbContext context)
        {
            this.context = context;
        }

        public async Task<DashboardViewModel> GetUserDashboardAsync(string userId)
        {
            var today = DateTime.UtcNow.Date;

            var userHabits = await context.Habits
                .AsNoTracking()
                .Where(h => h.UserId == userId && !h.IsDeleted && h.IsActive)
                .Select(h => new
                {
                    h.Id,
                    h.Title,
                    CategoryName = h.Category.Name,
                    LogDates = h.Logs.Select(l => l.CompletedOn.Date).ToList()
                })
                .ToListAsync();

            var habitCards = userHabits
                .Select(h => new HabitAllViewModel
                {
                    Id = h.Id,
                    Title = h.Title,
                    CategoryName = h.CategoryName,
                    IsCompletedToday = h.LogDates.Contains(today),
                    CurrentStreak = CalculateCurrentStreak(h.LogDates)
                })
                .OrderBy(h => h.IsCompletedToday)
                .ThenBy(h => h.Title)
                .ToList();

            int activeChallengesCount = await context.UsersChallenges
                .CountAsync(uc => uc.UserId == userId && !uc.IsCompleted);

            return new DashboardViewModel
            {
                TotalActiveHabits = habitCards.Count,
                CompletedTodayCount = habitCards.Count(h => h.IsCompletedToday),
                BestStreak = habitCards.Any() ? habitCards.Max(h => h.CurrentStreak) : 0,
                ActiveChallengesCount = activeChallengesCount,
                TodayHabits = habitCards
            };
        }

        private static int CalculateCurrentStreak(IEnumerable<DateTime> completedDates)
        {
            var uniqueDates = completedDates
                .Select(d => d.Date)
                .Distinct()
                .ToHashSet();

            var checkDate = DateTime.UtcNow.Date;

            if (!uniqueDates.Contains(checkDate))
            {
                checkDate = checkDate.AddDays(-1);
            }

            int streak = 0;
            while (uniqueDates.Contains(checkDate))
            {
                streak++;
                checkDate = checkDate.AddDays(-1);
            }

            return streak;
        }
    }
}

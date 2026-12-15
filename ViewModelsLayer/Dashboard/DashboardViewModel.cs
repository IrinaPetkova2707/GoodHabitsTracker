using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewModelsLayer.Habit;

namespace ViewModelsLayer.Dashboard
{
    public class DashboardViewModel
    {
        public int TotalActiveHabits { get; set; }

        public int CompletedTodayCount { get; set; }

        public int LongestStreak { get; set; }

        public int ActiveChallengesCount { get; set; }

        public IEnumerable<HabitAllViewModel> TodayHabits { get; set; } = new List<HabitAllViewModel>();
    }
}

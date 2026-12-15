using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModelsLayer.Habit
{
    public class HabitAllViewModel
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string CategoryName { get; set; } = null!;

        public bool IsCompletedToday { get; set; }

        public int CurrentStreak { get; set; }
    }
}

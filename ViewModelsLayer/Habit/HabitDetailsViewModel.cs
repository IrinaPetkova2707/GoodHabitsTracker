using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModelsLayer.Habit
{
    public class HabitDetailsViewModel
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        public string CategoryName { get; set; } = null!;

        public DateTime CreatedOn { get; set; }

        public int TotalCompletions { get; set; }

        public IEnumerable<DateTime> CompletedDates { get; set; } = new List<DateTime>();
    }
}

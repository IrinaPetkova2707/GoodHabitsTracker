using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewModelsLayer.Category;

namespace ViewModelsLayer.Habit
{
    public class AllHabitsQueryModel
    {
        public const int HabitsPerPage = 6;

        [Display(Name = "Search")]
        public string? SearchTerm { get; set; }

        [Display(Name = "Category")]
        public int? CategoryId { get; set; }

        [Display(Name = "Sorting")]
        public HabitSorting Sorting { get; set; }

        public int CurrentPage { get; set; } = 1;

        public int TotalHabitsCount { get; set; }

        public IEnumerable<CategorySelectViewModel> Categories { get; set; } = new List<CategorySelectViewModel>();

        public IEnumerable<HabitAllViewModel> Habits { get; set; } = new List<HabitAllViewModel>();
        public int TotalPages => (int)Math.Ceiling((double)TotalHabitsCount / HabitsPerPage);
    }
}

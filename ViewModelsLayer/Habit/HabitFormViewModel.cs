using DataLayer.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewModelsLayer.Category;

namespace ViewModelsLayer.Habit
{
    public class HabitFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "The title is mandatory.")]
        [StringLength(DataConstants.Habit.TitleMaxLength,
            MinimumLength = DataConstants.Habit.TitleMinLength,
            ErrorMessage = "The title must be between {1} and {2}.")]
        public string Title { get; set; } = null!;

        [StringLength(DataConstants.Habit.DescriptionMaxLength,
            ErrorMessage = "The description must not be more than {1}.")]
        public string? Description { get; set; }

        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        public IEnumerable<CategorySelectViewModel> Categories { get; set; } = new List<CategorySelectViewModel>();
    }
}

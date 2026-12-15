using DataLayer.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModelsLayer.Habit
{
    public class HabitLogFormViewModel
    {
        public int HabitId { get; set; }

        [StringLength(DataConstants.HabitLog.NoteMaxLength,
            ErrorMessage = "Бележката не може да надвишава {1} символа.")]
        public string? Note { get; set; }
    }
}

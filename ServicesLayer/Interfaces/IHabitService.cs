using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewModelsLayer.Category;
using ViewModelsLayer.Habit;

namespace ServicesLayer.Interfaces
{
    public interface IHabitService
    {
        Task<IEnumerable<CategorySelectViewModel>> GetCategoriesAsync();

        Task<bool> CategoryExistsAsync(int categoryId);

        Task CreateAsync(HabitFormViewModel model, string userId);

        Task<HabitFormViewModel?> GetForEditAsync(int habitId, string userId);

        Task<bool> EditAsync(HabitFormViewModel model, string userId);

        Task<bool> DeleteAsync(int habitId, string userId);

        Task<bool> ExistsAndOwnedByUserAsync(int habitId, string userId);

        Task<AllHabitsQueryModel> GetAllByUserAsync(AllHabitsQueryModel query, string userId);

        Task<HabitDetailsViewModel?> GetDetailsAsync(int habitId, string userId, int? year = null, int? month = null);

        Task<bool> ToggleLogAsync(int habitId, string userId, DateTime? date = null, string? note = null);
    }
}

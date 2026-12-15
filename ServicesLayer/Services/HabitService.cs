using DataLayer;
using ServicesLayer.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewModelsLayer.Category;
using ViewModelsLayer.Habit;
using Microsoft.EntityFrameworkCore;
using DataLayer.Models;

namespace ServicesLayer.Services
{
    public class HabitService : IHabitService
    {
        private readonly ApplicationDbContext context;

        public HabitService(ApplicationDbContext context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<CategorySelectViewModel>> GetCategoriesAsync()
        {
            return await context.Categories
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => new CategorySelectViewModel
                {
                    Id = c.Id,
                    Name = c.Name
                })
                .ToListAsync();
        }

        public async Task<bool> CategoryExistsAsync(int categoryId)
        {
            return await context.Categories
                .AnyAsync(c => c.Id == categoryId);
        }

        public async Task CreateAsync(HabitFormViewModel model, string userId)
        {
            var habit = new Habit
            {
                Title = model.Title.Trim(),
                Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim(),
                CategoryId = model.CategoryId,
                UserId = userId,
                CreatedOn = DateTime.UtcNow,
                IsDeleted = false
            };

            await context.Habits.AddAsync(habit);
            await context.SaveChangesAsync();
        }

        public async Task<HabitFormViewModel?> GetForEditAsync(int habitId, string userId)
        {
            var habit = await context.Habits
                .AsNoTracking()
                .FirstOrDefaultAsync(h => h.Id == habitId && h.UserId == userId && !h.IsDeleted);

            if (habit == null)
            {
                return null;
            }

            return new HabitFormViewModel
            {
                Id = habit.Id,
                Title = habit.Title,
                Description = habit.Description,
                CategoryId = habit.CategoryId,
                Categories = await GetCategoriesAsync()
            };
        }

        public async Task<bool> EditAsync(HabitFormViewModel model, string userId)
        {
            var habit = await context.Habits
                .FirstOrDefaultAsync(h => h.Id == model.Id && h.UserId == userId && !h.IsDeleted);

            if (habit == null)
            {
                return false;
            }

            habit.Title = model.Title.Trim();
            habit.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
            habit.CategoryId = model.CategoryId;

            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int habitId, string userId)
        {
            var habit = await context.Habits
                .FirstOrDefaultAsync(h => h.Id == habitId && h.UserId == userId && !h.IsDeleted);

            if (habit == null)
            {
                return false;
            }

            habit.IsDeleted = true;
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAndOwnedByUserAsync(int habitId, string userId)
        {
            return await context.Habits
                .AnyAsync(h => h.Id == habitId && h.UserId == userId && !h.IsDeleted);
        }

        public Task<AllHabitsQueryModel> GetAllByUserAsync(AllHabitsQueryModel query, string userId)
        {
            throw new NotImplementedException();
        }

        public Task<HabitDetailsViewModel?> GetDetailsAsync(int habitId, string userId)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ToggleTodayLogAsync(int habitId, string userId, string? note = null)
        {
            throw new NotImplementedException();
        }
    }
}

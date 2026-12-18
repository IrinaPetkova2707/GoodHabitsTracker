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
using System.Globalization;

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

        public async Task<AllHabitsQueryModel> GetAllByUserAsync(AllHabitsQueryModel query, string userId)
        {
            var habitsQuery = context.Habits
                .AsNoTracking()
                .Where(h => h.UserId == userId && !h.IsDeleted);

            if (query.CategoryId.HasValue)
            {
                habitsQuery = habitsQuery.Where(h => h.CategoryId == query.CategoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(query.SearchTerm))
            {
                string searchTerm = query.SearchTerm.Trim().ToLower();
                habitsQuery = habitsQuery.Where(h =>
                    h.Title.ToLower().Contains(searchTerm) ||
                    (h.Description != null && h.Description.ToLower().Contains(searchTerm)));
            }

            query.TotalHabitsCount = await habitsQuery.CountAsync();

            var today = DateTime.UtcNow.Date;

            var rawHabits = await habitsQuery
                .Select(h => new
                {
                    h.Id,
                    h.Title,
                    h.CreatedOn,
                    CategoryName = h.Category.Name,
                    LogDates = h.Logs.Select(l => l.CompletedOn.Date).ToList()
                })
                .ToListAsync();

            var mappedHabits = rawHabits.Select(h => new HabitAllViewModel
            {
                Id = h.Id,
                Title = h.Title,
                CategoryName = h.CategoryName,
                IsCompletedToday = h.LogDates.Contains(today),
                CurrentStreak = CalculateCurrentStreak(h.LogDates)
            });

            mappedHabits = query.Sorting switch
            {
                HabitSorting.Title => mappedHabits.OrderBy(h => h.Title),
                HabitSorting.LongestStreak => mappedHabits.OrderByDescending(h => h.CurrentStreak),
                _ => mappedHabits.OrderByDescending(h => h.Id)
            };

            var totalPages = (int)Math.Ceiling((double)query.TotalHabitsCount / AllHabitsQueryModel.HabitsPerPage);
            if (query.CurrentPage < 1) query.CurrentPage = 1;
            if (totalPages > 0 && query.CurrentPage > totalPages) query.CurrentPage = totalPages;
            
            query.Habits = mappedHabits
                .Skip((query.CurrentPage - 1) * AllHabitsQueryModel.HabitsPerPage)
                .Take(AllHabitsQueryModel.HabitsPerPage)
                .ToList();

            query.Categories = await GetCategoriesAsync();

            return query;
        }

        public async Task<HabitDetailsViewModel?> GetDetailsAsync(int habitId, string userId, int? year = null, int? month = null)
        {
            var habit = await context.Habits
            .AsNoTracking()
            .Include(h => h.Category)
            .Include(h => h.Logs)
            .FirstOrDefaultAsync(h => h.Id == habitId && h.UserId == userId && !h.IsDeleted);

            if (habit == null)
            {
                return null;
            }

            var now = DateTime.UtcNow;
            int targetYear = year ?? now.Year;
            int targetMonth = month ?? now.Month;

            if (targetMonth < 1 || targetMonth > 12)
            {
                targetMonth = now.Month;
                targetYear = now.Year;
            }

            var allDates = habit.Logs.Select(l => l.CompletedOn.Date).ToList();

            var monthLogs = habit.Logs
                .Where(l => l.CompletedOn.Year == targetYear && l.CompletedOn.Month == targetMonth)
                .OrderByDescending(l => l.CompletedOn)
                .Select(l => new HabitLogItemViewModel
                {
                    Date = l.CompletedOn.Date,
                    Note = l.Note
                })
                .ToList();

            return new HabitDetailsViewModel
            {
                Id = habit.Id,
                Title = habit.Title,
                Description = habit.Description,
                CategoryName = habit.Category.Name,
                CreatedOn = habit.CreatedOn,
                CurrentStreak = CalculateCurrentStreak(allDates),
                TotalCompletions = allDates.Count,
                SelectedYear = targetYear,
                SelectedMonth = targetMonth,
                Logs = monthLogs
            };
        }

        public async Task<bool> ToggleLogAsync(int habitId, string userId, DateTime? date = null, string? note = null)
        {
            var targetDate = (date ?? DateTime.UtcNow).Date;

            // To prevent entering future dates
            if (targetDate > DateTime.UtcNow.Date)
            {
                return false;
            }

            var habitExists = await ExistsAndOwnedByUserAsync(habitId, userId);
            if (!habitExists)
            {
                return false;
            }

            var existingLog = await context.HabitLogs
                .FirstOrDefaultAsync(l => l.HabitId == habitId && l.CompletedOn.Date == targetDate);

            if (existingLog != null)
            {
                context.HabitLogs.Remove(existingLog);
            }
            else
            {
                var log = new HabitLog
                {
                    HabitId = habitId,
                    CompletedOn = targetDate,
                    Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim()
                };

                await context.HabitLogs.AddAsync(log);
            }

            await context.SaveChangesAsync();
            return true;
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

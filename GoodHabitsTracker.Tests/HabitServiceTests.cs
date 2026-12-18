using DataLayer;
using DataLayer.Models;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using ServicesLayer.Services;
using ViewModelsLayer.Habit;

namespace GoodHabitsTracker.Tests
{
    [TestFixture]
    public class HabitServiceTests
    {
        private ApplicationDbContext context = null!;
        private HabitService habitService = null!;
        private const string UserId = "user-1";
        private const string OtherUserId = "user-2";

        [SetUp]
        public async Task Setup()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            context = new ApplicationDbContext(options);

            await context.Categories.AddRangeAsync(
                new Category { Id = 1, Name = "Health and sport" },
                new Category { Id = 2, Name = "Productivity" }
            );
            await context.SaveChangesAsync();

            habitService = new HabitService(context);
        }

        [TearDown]
        public void TearDown()
        {
            context.Dispose();
        }

        [Test]
        public async Task CreateAsync_ShouldAddHabitToDatabase()
        {
            var model = new HabitFormViewModel
            {
                Title = "  Drink Water  ",
                Description = "  2 liters daily  ",
                CategoryId = 1
            };

            await habitService.CreateAsync(model, UserId);

            var habit = await context.Habits.FirstOrDefaultAsync();
            Assert.That(habit, Is.Not.Null);
            Assert.That(habit!.Title, Is.EqualTo("Drink Water"));
            Assert.That(habit.Description, Is.EqualTo("2 liters daily"));
            Assert.That(habit.UserId, Is.EqualTo(UserId));
            Assert.That(habit.IsDeleted, Is.False);
        }

        [Test]
        public async Task EditAsync_ShouldUpdateHabit_WhenOwnedByUser()
        {
            var habit = new Habit
            {
                Title = "Old Title",
                CategoryId = 1,
                UserId = UserId,
                CreatedOn = DateTime.UtcNow
            };
            await context.Habits.AddAsync(habit);
            await context.SaveChangesAsync();

            var editModel = new HabitFormViewModel
            {
                Id = habit.Id,
                Title = "New Title",
                Description = "Updated",
                CategoryId = 2
            };

            bool result = await habitService.EditAsync(editModel, UserId);

            Assert.That(result, Is.True);
            var updated = await context.Habits.FindAsync(habit.Id);
            Assert.That(updated!.Title, Is.EqualTo("New Title"));
            Assert.That(updated.CategoryId, Is.EqualTo(2));
        }

        [Test]
        public async Task EditAsync_ShouldReturnFalse_WhenUserDoesNotOwnHabit()
        {
            var habit = new Habit
            {
                Title = "User 1 Habit",
                CategoryId = 1,
                UserId = UserId,
                CreatedOn = DateTime.UtcNow
            };
            await context.Habits.AddAsync(habit);
            await context.SaveChangesAsync();

            var editModel = new HabitFormViewModel
            {
                Id = habit.Id,
                Title = "Hacked",
                CategoryId = 1
            };

            bool result = await habitService.EditAsync(editModel, OtherUserId);
            Assert.That(result, Is.False);
        }

        [Test]
        public async Task DeleteAsync_ShouldSoftDeleteHabit()
        {
            var habit = new Habit
            {
                Title = "To Delete",
                CategoryId = 1,
                UserId = UserId,
                CreatedOn = DateTime.UtcNow
            };
            await context.Habits.AddAsync(habit);
            await context.SaveChangesAsync();

            bool result = await habitService.DeleteAsync(habit.Id, UserId);

            Assert.That(result, Is.True);
            var deleted = await context.Habits.FindAsync(habit.Id);
            Assert.That(deleted!.IsDeleted, Is.True);
        }

        [Test]
        public async Task ToggleLogAsync_ShouldAddAndRemoveLog_ForToday()
        {
            var habit = new Habit
            {
                Title = "Read",
                CategoryId = 2,
                UserId = UserId,
                CreatedOn = DateTime.UtcNow
            };
            await context.Habits.AddAsync(habit);
            await context.SaveChangesAsync();

            bool added = await habitService.ToggleLogAsync(habit.Id, UserId, DateTime.UtcNow.Date, "20 pages");
            Assert.That(added, Is.True);
            Assert.That(await context.HabitLogs.CountAsync(), Is.EqualTo(1));

            bool removed = await habitService.ToggleLogAsync(habit.Id, UserId, DateTime.UtcNow.Date);
            Assert.That(removed, Is.True);
            Assert.That(await context.HabitLogs.CountAsync(), Is.EqualTo(0));
        }

        [Test]
        public async Task ToggleLogAsync_ShouldReturnFalse_ForFutureDate()
        {
            var habit = new Habit
            {
                Title = "Run",
                CategoryId = 1,
                UserId = UserId,
                CreatedOn = DateTime.UtcNow
            };
            await context.Habits.AddAsync(habit);
            await context.SaveChangesAsync();

            bool result = await habitService.ToggleLogAsync(habit.Id, UserId, DateTime.UtcNow.Date.AddDays(1));
            Assert.That(result, Is.False);
        }

        [Test]
        public async Task GetAllByUserAsync_ShouldFilterAndPaginateCorrectly()
        {
            await context.Habits.AddRangeAsync(
                new Habit { Title = "Alpha Run", CategoryId = 1, UserId = UserId, CreatedOn = DateTime.UtcNow },
                new Habit { Title = "Beta Code", CategoryId = 2, UserId = UserId, CreatedOn = DateTime.UtcNow },
                new Habit { Title = "Other User Habit", CategoryId = 1, UserId = OtherUserId, CreatedOn = DateTime.UtcNow }
            );
            await context.SaveChangesAsync();

            var query = new AllHabitsQueryModel
            {
                CategoryId = 1,
                Sorting = HabitSorting.Title
            };

            var result = await habitService.GetAllByUserAsync(query, UserId);

            Assert.That(result.TotalHabitsCount, Is.EqualTo(1));
            Assert.That(result.Habits.First().Title, Is.EqualTo("Alpha Run"));
        }
        [Test]
        public async Task GetCategoriesAsync_And_CategoryExistsAsync_ShouldWorkCorrectly()
        {
            var categories = (await habitService.GetCategoriesAsync()).ToList();

            Assert.That(categories.Count, Is.EqualTo(2));
            Assert.That(categories[0].Name, Is.EqualTo("Health and sport"));
            Assert.That(await habitService.CategoryExistsAsync(1), Is.True);
            Assert.That(await habitService.CategoryExistsAsync(999), Is.False);
        }

        [Test]
        public async Task GetForEditAsync_ShouldReturnModel_OnlyForOwner()
        {
            var habit = new Habit
            {
                Title = "Edit Me",
                Description = "Desc",
                CategoryId = 1,
                UserId = UserId,
                CreatedOn = DateTime.UtcNow
            };
            await context.Habits.AddAsync(habit);
            await context.SaveChangesAsync();

            var ownerResult = await habitService.GetForEditAsync(habit.Id, UserId);
            var otherResult = await habitService.GetForEditAsync(habit.Id, OtherUserId);

            Assert.That(ownerResult, Is.Not.Null);
            Assert.That(ownerResult!.Title, Is.EqualTo("Edit Me"));
            Assert.That(ownerResult.Categories.Count(), Is.EqualTo(2));
            Assert.That(otherResult, Is.Null);
        }

        [Test]
        public async Task GetDetailsAsync_ShouldReturnDetailsWithLogsAndStreak()
        {
            var today = DateTime.UtcNow.Date;
            var habit = new Habit
            {
                Title = "Daily Walk",
                Description = "Walk outside",
                CategoryId = 1,
                UserId = UserId,
                CreatedOn = today.AddDays(-5)
            };
            await context.Habits.AddAsync(habit);
            await context.SaveChangesAsync();

            await context.HabitLogs.AddRangeAsync(
                new HabitLog { HabitId = habit.Id, CompletedOn = today, Note = "Morning" },
                new HabitLog { HabitId = habit.Id, CompletedOn = today.AddDays(-1) }
            );
            await context.SaveChangesAsync();

            var details = await habitService.GetDetailsAsync(habit.Id, UserId, today.Year, today.Month);

            Assert.That(details, Is.Not.Null);
            Assert.That(details!.Title, Is.EqualTo("Daily Walk"));
            Assert.That(details.CurrentStreak, Is.EqualTo(2));
            Assert.That(details.TotalCompletions, Is.EqualTo(2));
            Assert.That(details.Logs.Count(), Is.EqualTo(2));
        }

        [Test]
        public async Task GetDetailsAsync_ShouldReturnNull_WhenNotOwnedOrDeleted()
        {
            var habit = new Habit
            {
                Title = "Secret",
                CategoryId = 1,
                UserId = UserId,
                CreatedOn = DateTime.UtcNow,
                IsDeleted = true
            };
            await context.Habits.AddAsync(habit);
            await context.SaveChangesAsync();

            var result = await habitService.GetDetailsAsync(habit.Id, UserId);
            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task GetAllByUserAsync_ShouldFilterBySearchTerm_AndSortByLongestStreak()
        {
            var today = DateTime.UtcNow.Date;
            var habit1 = new Habit { Title = "Short Streak", CategoryId = 1, UserId = UserId, CreatedOn = today };
            var habit2 = new Habit { Title = "Long Streak", CategoryId = 1, UserId = UserId, CreatedOn = today };
            await context.Habits.AddRangeAsync(habit1, habit2);
            await context.SaveChangesAsync();

            await context.HabitLogs.AddRangeAsync(
                new HabitLog { HabitId = habit1.Id, CompletedOn = today },
                new HabitLog { HabitId = habit2.Id, CompletedOn = today },
                new HabitLog { HabitId = habit2.Id, CompletedOn = today.AddDays(-1) },
                new HabitLog { HabitId = habit2.Id, CompletedOn = today.AddDays(-2) }
            );
            await context.SaveChangesAsync();

            var query = new AllHabitsQueryModel
            {
                SearchTerm = "streak",
                Sorting = HabitSorting.LongestStreak
            };

            var result = await habitService.GetAllByUserAsync(query, UserId);

            Assert.That(result.TotalHabitsCount, Is.EqualTo(2));
            Assert.That(result.Habits.First().Title, Is.EqualTo("Long Streak"));
            Assert.That(result.Habits.First().CurrentStreak, Is.EqualTo(3));
        }
    }
}
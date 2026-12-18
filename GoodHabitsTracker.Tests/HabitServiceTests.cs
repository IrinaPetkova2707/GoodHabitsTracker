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
    }
}
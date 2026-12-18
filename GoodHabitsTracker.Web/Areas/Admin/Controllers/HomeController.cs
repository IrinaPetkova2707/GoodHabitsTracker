using DataLayer;
using DataLayer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GoodHabitsTracker.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Administrator")]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext dbContext;

        public HomeController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            ViewBag.TotalUsers = await dbContext.Users.CountAsync();
            ViewBag.TotalHabits = await dbContext.Habits.CountAsync();
            ViewBag.TotalLogs = await dbContext.HabitLogs.CountAsync();
            ViewBag.TotalChallenges = await dbContext.Challenges.CountAsync();

            var users = await dbContext.Users
                .OrderBy(u => u.Email)
                .Select(u => new
                {
                    u.Email,
                    u.UserName,
                    HabitsCount = u.Habits.Count
                })
                .ToListAsync();

            return View(users);
        }

        [HttpGet]
        public IActionResult CreateChallenge()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateChallenge(string title, string description, int durationDays)
        {
            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(description) || durationDays < 1)
            {
                TempData["ErrorMessage"] = "Please fill in all fields correctly (duration must be at least 1 day).";
                return View();
            }

            var challenge = new Challenge
            {
                Title = title.Trim(),
                Description = description.Trim(),
                DurationDays = durationDays
            };

            await dbContext.Challenges.AddAsync(challenge);
            await dbContext.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Challenge \"{challenge.Title}\" was created successfully!";
            return RedirectToAction("All", "Challenges", new { area = "" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteChallenge(int id)
        {
            var challenge = await dbContext.Challenges.FindAsync(id);
            if (challenge == null)
            {
                TempData["ErrorMessage"] = "Challenge not found.";
                return RedirectToAction("All", "Challenges", new { area = "" });
            }

            dbContext.Challenges.Remove(challenge);
            await dbContext.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Challenge \"{challenge.Title}\" was deleted.";
            return RedirectToAction("All", "Challenges", new { area = "" });
        }
    }
}

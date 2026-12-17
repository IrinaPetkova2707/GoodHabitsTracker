using DataLayer;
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
    }
}

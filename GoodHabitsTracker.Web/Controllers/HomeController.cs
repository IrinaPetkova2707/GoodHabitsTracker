using GoodHabitsTracker.Web.Extensions;
using GoodHabitsTracker.Web.Models;
using Microsoft.AspNetCore.Mvc;
using ServicesLayer.Interfaces;
using System.Diagnostics;

namespace GoodHabitsTracker.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IStatisticsService statisticsService;

        public HomeController(IStatisticsService statisticsService)
        {
            this.statisticsService = statisticsService;
        }

        public async Task<IActionResult> Index()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                string? userId = User.GetUserId();
                if (userId != null)
                {
                    var dashboardModel = await statisticsService.GetUserDashboardAsync(userId);
                    return View("Dashboard", dashboardModel);
                }
            }

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

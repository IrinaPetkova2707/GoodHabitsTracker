using GoodHabitsTracker.Web.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServicesLayer.Interfaces;
using ViewModelsLayer.Habit;

namespace GoodHabitsTracker.Web.Controllers
{
    [Authorize]
    public class HabitsController : Controller
    {
        private readonly IHabitService habitService;

        public HabitsController(IHabitService habitService)
        {
            this.habitService = habitService;
        }

        [HttpGet]
        public async Task<IActionResult> All([FromQuery] AllHabitsQueryModel query)
        {
            string? userId = User.GetUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var model = await habitService.GetAllByUserAsync(query, userId);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, int? year, int? month)
        {
            string? userId = User.GetUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var model = await habitService.GetDetailsAsync(id, userId, year, month);
            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new HabitFormViewModel
            {
                Categories = await habitService.GetCategoriesAsync()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HabitFormViewModel model)
        {
            string? userId = User.GetUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            if (!await habitService.CategoryExistsAsync(model.CategoryId))
            {
                ModelState.AddModelError(nameof(model.CategoryId), "Selected category does not exist.");
            }

            if (!ModelState.IsValid)
            {
                model.Categories = await habitService.GetCategoriesAsync();
                return View(model);
            }

            await habitService.CreateAsync(model, userId);
            TempData["SuccessMessage"] = "Habit created successfully!";

            return RedirectToAction(nameof(All));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            string? userId = User.GetUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var model = await habitService.GetForEditAsync(id, userId);
            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, HabitFormViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            string? userId = User.GetUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            if (!await habitService.CategoryExistsAsync(model.CategoryId))
            {
                ModelState.AddModelError(nameof(model.CategoryId), "Selected category does not exist.");
            }

            if (!ModelState.IsValid)
            {
                model.Categories = await habitService.GetCategoriesAsync();
                return View(model);
            }

            bool edited = await habitService.EditAsync(model, userId);
            if (!edited)
            {
                return NotFound();
            }

            TempData["SuccessMessage"] = "Habit updated successfully!";
            return RedirectToAction(nameof(Details), new { id = model.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            string? userId = User.GetUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            bool deleted = await habitService.DeleteAsync(id, userId);
            if (!deleted)
            {
                return NotFound();
            }

            TempData["SuccessMessage"] = "Habit deleted successfully.";
            return RedirectToAction(nameof(All));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleLog(int id, DateTime? date, string? note, string? returnUrl)
        {
            string? userId = User.GetUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            bool toggled = await habitService.ToggleLogAsync(id, userId, date, note);
            if (!toggled)
            {
                return NotFound();
            }

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            var targetDate = date ?? DateTime.UtcNow.Date;
            return RedirectToAction(nameof(Details), new { id, year = targetDate.Year, month = targetDate.Month });
        }
    }
}

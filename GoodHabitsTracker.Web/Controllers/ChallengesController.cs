using GoodHabitsTracker.Web.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServicesLayer.Interfaces;

namespace GoodHabitsTracker.Web.Controllers
{
    [Authorize]
    public class ChallengesController : Controller
    {
        private readonly IChallengeService challengeService;

        public ChallengesController(IChallengeService challengeService)
        {
            this.challengeService = challengeService;
        }

        [HttpGet]
        public async Task<IActionResult> All()
        {
            string? userId = User.GetUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var challenges = await challengeService.GetAllAsync(userId);
            return View(challenges);
        }
        [HttpGet]
        public async Task<IActionResult> Mine()
        {
            string? userId = User.GetUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var allChallenges = await challengeService.GetAllAsync(userId);
            var myChallenges = allChallenges.Where(c => c.IsJoined).ToList();

            return View(myChallenges);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            string? userId = User.GetUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var allChallenges = await challengeService.GetAllAsync(userId);
            var challenge = allChallenges.FirstOrDefault(c => c.Id == id);
            if (challenge == null)
            {
                return NotFound();
            }

            return View(challenge);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Join(int id)
        {
            string? userId = User.GetUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            bool joined = await challengeService.JoinAsync(id, userId);
            if (!joined)
            {
                TempData["ErrorMessage"] = "Unable to join this challenge.";
                return RedirectToAction(nameof(All));
            }

            TempData["SuccessMessage"] = "You have joined the challenge!";
            return RedirectToAction(nameof(All));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Leave(int id)
        {
            string? userId = User.GetUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            bool left = await challengeService.LeaveAsync(id, userId);
            if (!left)
            {
                TempData["ErrorMessage"] = "Unable to leave this challenge.";
                return RedirectToAction(nameof(All));
            }

            TempData["SuccessMessage"] = "You have left the challenge.";
            return RedirectToAction(nameof(All));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Complete(int id)
        {
            string? userId = User.GetUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            bool completed = await challengeService.CompleteAsync(id, userId);
            if (!completed)
            {
                TempData["ErrorMessage"] = "Unable to complete this challenge.";
                return RedirectToAction(nameof(All));
            }

            TempData["SuccessMessage"] = "Congratulations! Challenge completed!";
            return RedirectToAction(nameof(All));
        }
    }
}

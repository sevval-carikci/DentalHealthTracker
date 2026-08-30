using DentalHealthTracker.Entities.Models;
using DentalHealthTracker.Services.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using DentalHealthTracker.Presentation.ViewModels;
using DentalHealthTracker.Presentation.Filters;

namespace DentalHealthTracker.Presentation.Controllers
{
    [ServiceFilter(typeof(LoginRequiredFilter))]
    public class GoalController : Controller
    {
        private readonly IGoalService _goalService;
        private readonly IGoalRecordService _goalRecordService;

        public GoalController(
            IGoalService goalService,
            IGoalRecordService goalRecordService)
        {
            _goalService = goalService;
            _goalRecordService = goalRecordService;
        }


        [HttpGet]
        public IActionResult Create() //hedef formu.
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Goal goal)
        {
            var userId = HttpContext.Session.GetInt32("UserId")!.Value;
            goal.UserId = userId;

            _goalService.CreateGoal(goal);

            return RedirectToAction("Index", "DentalHealth");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var goal = _goalService.GetGoalById(id, true);
            if (goal is null)
                return NotFound();

            var userId = HttpContext.Session.GetInt32("UserId")!.Value;
            if (goal.UserId != userId)
                return Forbid();

            return View(goal);
        }

        [HttpPost]
        public IActionResult Edit(Goal goal)
        {
            var userId = HttpContext.Session.GetInt32("UserId")!.Value;
            if (goal.UserId != userId)
                return Forbid();

            _goalService.UpdateGoal(goal);
            return RedirectToAction("Index", "DentalHealth");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var goal = _goalService.GetGoalById(id, false);
            if (goal is null)
                return NotFound();

            var userId = HttpContext.Session.GetInt32("UserId")!.Value;
            if (goal.UserId != userId)
                return Forbid();

            var recordCount = _goalRecordService.GetGoalRecordsByGoalId(id, false).Count();

            var model = new GoalDeleteViewModel
            {
                Goal = goal,
                RecordCount = recordCount
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult Delete(Goal goal)
        {
            var userId = HttpContext.Session.GetInt32("UserId")!.Value;
            if (goal.UserId != userId)
                return Forbid();

            _goalService.DeleteGoal(goal);
            return RedirectToAction("Index", "DentalHealth");
        }
    }
}
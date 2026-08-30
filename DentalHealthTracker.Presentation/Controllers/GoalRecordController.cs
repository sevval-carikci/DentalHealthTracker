using DentalHealthTracker.Entities.Models;
using DentalHealthTracker.Presentation.Filters;
using DentalHealthTracker.Services;
using DentalHealthTracker.Services.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace DentalHealthTracker.Presentation.Controllers
{
    [ServiceFilter(typeof(LoginRequiredFilter))]
    public class GoalRecordController : Controller
    {
        private readonly IGoalRecordService _goalRecordService;
        private readonly IGoalService _goalService;

        public GoalRecordController(
            IGoalRecordService goalRecordService,
            IGoalService goalService)
        {
            _goalRecordService = goalRecordService;
            _goalService = goalService;
        }

        [HttpGet]
        public IActionResult Create() //hedef formu.
        {
            var userId = HttpContext.Session.GetInt32("UserId")!.Value;
            var goals = _goalService.GetGoalsByUserId(userId, false);
            return View(goals);
        }

        [HttpPost]
        public IActionResult Create(GoalRecord goalRecord)
        {
            if (!IsOwner(goalRecord.GoalId))
                return Forbid();
                
            _goalRecordService.CreateGoalRecord(goalRecord);
            return RedirectToAction("Index", "DentalHealth");
        }

        private bool IsOwner(int goalId)
        {
            var userId = HttpContext.Session.GetInt32("UserId")!.Value;
            var goal = _goalService.GetGoalById(goalId, false);
            return goal != null && goal.UserId == userId;
        }
    }
}
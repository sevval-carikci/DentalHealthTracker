using System.Collections.Immutable;
using System.Reflection.Metadata.Ecma335;
using DentalHealthTracker.Entities.Models;
using DentalHealthTracker.Presentation.Filters;
using DentalHealthTracker.Presentation.ViewModels;
using DentalHealthTracker.Services.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace DentalHealthTracker.Presentation.Controllers
{
    [ServiceFilter(typeof(LoginRequiredFilter))]
    public class DentalHealthController : Controller
    {
        private readonly IGoalService _goalService;
        private readonly IGoalRecordService _goalRecordService;
        private readonly IHealthNoteService _healthNoteService;
        private readonly ISuggestionService _suggestionService;

        public DentalHealthController(
            IGoalService goalService,
            IGoalRecordService goalRecordService,
            IHealthNoteService healthNoteService,
            ISuggestionService suggestionService)
        {
            _goalService = goalService;
            _goalRecordService = goalRecordService;
            _healthNoteService = healthNoteService;
            _suggestionService = suggestionService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId")!.Value;

            var goals = _goalService.GetGoalsByUserId(userId, false).ToList();
            var goalList = new List<GoalListViewModel>();

            foreach(var goal in goals)
            {
                var goalRecords = _goalRecordService.GetGoalRecordsByGoalId(goal.GoalId, false).ToList();
                var totalRecords = goalRecords.Count;
                var completedRecords = goalRecords.Count(r => r.IsCompleted);   
                var completionRate = totalRecords == 0 ? 0 : (double)completedRecords / totalRecords * 100;

                goalList.Add(new GoalListViewModel
                {
                    Goal = goal,
                    TotalRecords = totalRecords,
                    CompletedRecords = completedRecords,
                    CompletionRate = completionRate,
                    Records = goalRecords.OrderByDescending(r => r.RecordDate).ToList()
                });
            }

            var sevenDaysAgo = DateTime.Now.AddDays(-7);
            var recentRecords = _goalRecordService.GetGoalRecordsByUserId(userId, false)
                .Where(r => r.RecordDate >= sevenDaysAgo)
                .ToList();
            
            var recordsLast7Days = recentRecords.Count();
            var completedLast7Days = recentRecords.Count(r => r.IsCompleted);
            var completionRateLast7Days = recordsLast7Days == 0
                ? 0
                : (double)completedLast7Days / recordsLast7Days * 100;

            var suggestions = _suggestionService.GetAllSuggestions(false).ToList();
            var randomSuggestion = suggestions.Count > 0
                ? suggestions[new Random().Next(suggestions.Count)]
                : null;

            var healthNotes = _healthNoteService.GetHealthNotesByUserId(userId, false).ToList();

            var model = new DentalHealthViewModel    
            {
                Goals = goalList,
                RecordsLast7Days = recordsLast7Days,
                CompletedLast7Days = completedLast7Days,
                CompletionRateLast7Days = completionRateLast7Days,
                RandomSuggestion = randomSuggestion,
                HealthNotes = healthNotes
            };
            
            return View(model);
        }
    }
}
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using DentalHealthTracker.Presentation.Models;
using DentalHealthTracker.Services.Contracts;
using DentalHealthTracker.Presentation.ViewModels;
using DentalHealthTracker.Presentation.Filters;

namespace DentalHealthTracker.Presentation.Controllers;

[ServiceFilter(typeof(LoginRequiredFilter))]
public class HomeController : Controller
{
    private readonly IGoalRecordService _goalRecordService;
    private readonly ISuggestionService _suggestionService;

    public HomeController(IGoalRecordService goalRecordService, ISuggestionService suggestionService)
    {
        _goalRecordService = goalRecordService;
        _suggestionService = suggestionService;
    }

    public IActionResult Index()
    {
        var userId = HttpContext.Session.GetInt32("UserId")!.Value;
        var userFullName = HttpContext.Session.GetString("UserFullName") ?? string.Empty; 
 
        var sevenDaysAgo = DateTime.Now.AddDays(-7);

        var records = _goalRecordService.GetGoalRecordsByUserId(userId, false)
        .Where(r => r.RecordDate >= sevenDaysAgo)
        .ToList();

        var totalRecords = records.Count;
        var completedRecords = records.Count(r => r.IsCompleted);
        var completionRate = totalRecords == 0
        ? 0
        : (double)completedRecords / totalRecords * 100;

        var suggestions = _suggestionService.GetAllSuggestions(false).ToList();
        var randomSuggesstion = suggestions.Count > 0
        ? suggestions[new Random().Next(suggestions.Count)]
        : null;

        var model = new HomeViewModel
        {
            UserFullName = userFullName,
            RecordsLast7Days = totalRecords,
            CompletedLast7Days = completedRecords,
            CompletionRateLast7Days = completionRate,
            RandomSuggestion = randomSuggesstion
        };

        return View(model);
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

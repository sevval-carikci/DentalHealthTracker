using DentalHealthTracker.Entities.Models;

namespace DentalHealthTracker.Presentation.ViewModels
{
    public class HomeViewModel
    {
        public string UserFullName { get; set; } = null!;
        public int RecordsLast7Days { get; set; }
        public int CompletedLast7Days { get; set; }
        public double CompletionRateLast7Days { get; set; }
        public Suggestion? RandomSuggestion { get; set; }
    }
}
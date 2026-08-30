using DentalHealthTracker.Entities.Models;

namespace DentalHealthTracker.Presentation.ViewModels
{
    public class DentalHealthViewModel
    {
        //Durum sekmesi
        public int RecordsLast7Days {get; set; }
        public int CompletedLast7Days {get; set; }
        public double CompletionRateLast7Days {get; set; }
        public Suggestion? RandomSuggestion {get; set; }
        public List<HealthNote> HealthNotes {get; set; } = new();
        
        //Durumda form için, hedefte listeleme için
        public List<GoalListViewModel> Goals {get; set; } = new();
    }
}
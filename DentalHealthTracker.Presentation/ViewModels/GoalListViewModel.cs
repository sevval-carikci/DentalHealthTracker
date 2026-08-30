using DentalHealthTracker.Entities.Models;

namespace DentalHealthTracker.Presentation.ViewModels
{
    public class GoalListViewModel
    {
        public Goal Goal { get; set; } = null!;
        public int TotalRecords { get; set; }
        public int CompletedRecords { get; set; }
        public double CompletionRate { get; set; }
        public List<GoalRecord> Records {get; set; } = new();
    }
}
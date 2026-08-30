using DentalHealthTracker.Entities.Models;

namespace DentalHealthTracker.Presentation.ViewModels
{
    public class GoalDeleteViewModel
    {
        public Goal Goal { get; set; } = null!;
        public int RecordCount { get; set; }
    }
}
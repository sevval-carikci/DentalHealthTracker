namespace DentalHealthTracker.Entities.Models
{
    public class Goal
    {
        public int GoalId { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string PeriodUnit { get; set; } = string.Empty;
        public int Frequency { get; set; }
        public string Importance { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public User User {get; set; } = null!; //navigation property
    }
}
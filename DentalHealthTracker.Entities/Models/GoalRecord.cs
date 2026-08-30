namespace DentalHealthTracker.Entities.Models
{
    public class GoalRecord
    {
        public int GoalRecordId { get; set; }
        public int GoalId { get; set; }
        public DateTime RecordDate { get; set; }
        public TimeSpan RecordTime { get; set; }
        public int Duration { get; set; }
        public bool IsCompleted { get; set; }
        public Goal Goal { get; set; } = null!;
    }
}   
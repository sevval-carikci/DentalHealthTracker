namespace DentalHealthTracker.Entities.Models
{
    public class HealthNote
    {
        public int HealthNoteId { get; set; }
        public int UserId { get; set; }
        public string Description { get; set; } = string.Empty;
        public string? ImagePath { get; set; }
        public DateTime CreatedDate { get; set; }
        public User User { get; set; } = null!;

    }
} 
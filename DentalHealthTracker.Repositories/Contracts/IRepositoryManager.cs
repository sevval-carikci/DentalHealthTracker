namespace DentalHealthTracker.Repositories.Contracts
{
    public interface IRepositoryManager
    {
        IUserRepository User {get; } //manager üzerinden IUserRepository e ulaşabileceğim. get ile okumamız yeterli değiştirmeye gerek yok.
        IGoalRepository Goal {get; }
        IGoalRecordRepository GoalRecord {get; }
        IHealthNoteRepository HealthNote {get; }
        ISuggestionRepository Suggestion {get; }
        void Save();
    }
}
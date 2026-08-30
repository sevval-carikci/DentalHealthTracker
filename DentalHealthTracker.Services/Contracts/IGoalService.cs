using DentalHealthTracker.Entities.Models;

namespace DentalHealthTracker.Services.Contracts
{
    public interface IGoalService
    {
        IEnumerable<Goal> GetAllGoals(bool trackChanges);
        IEnumerable<Goal> GetGoalsByUserId(int userId, bool trackChanges);
        Goal? GetGoalById(int id, bool trackChanges);
        void CreateGoal(Goal goal);
        void UpdateGoal(Goal goal);
        void DeleteGoal(Goal goal);

    }
}
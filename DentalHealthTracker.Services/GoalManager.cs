using DentalHealthTracker.Entities.Models;
using DentalHealthTracker.Repositories.Contracts;
using DentalHealthTracker.Services.Contracts;

namespace DentalHealthTracker.Services
{
    public class GoalManager : IGoalService
    {
        private readonly IRepositoryManager _manager;

        public GoalManager(IRepositoryManager manager)
        {
            _manager = manager;
        }

        public void CreateGoal(Goal goal)
        {
            _manager.Goal.Create(goal);
            _manager.Save();
        }

        public void DeleteGoal(Goal goal)
        {
            _manager.Goal.Delete(goal);
            _manager.Save();
        }

        public IEnumerable<Goal> GetAllGoals(bool trackChanges)
        {
           return _manager.Goal.FindAll(trackChanges);
        }

        public Goal? GetGoalById(int id, bool trackChanges)
        {
            return _manager.Goal.FindByCondition(
                g => g.GoalId == id,
                trackChanges);
        }

        public IEnumerable<Goal> GetGoalsByUserId(int userId, bool trackChanges)
        {
            return _manager.Goal.FindAll(trackChanges)
            .Where(g => g.UserId == userId)
            .ToList();
        }

        public void UpdateGoal(Goal goal)
        {
            _manager.Goal.Update(goal);
            _manager.Save();
        }
    }
}
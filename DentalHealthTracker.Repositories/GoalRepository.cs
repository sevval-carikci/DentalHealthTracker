using DentalHealthTracker.Entities.Models;
using DentalHealthTracker.Repositories.Contracts;
using DentalHealthTracker.Repositories.Data;

namespace DentalHealthTracker.Repositories
{
    public class GoalRepository : RepositoryBase<Goal>, IGoalRepository
    {
        public GoalRepository(RepositoryContext context)
            :base(context)
        {
            
        }
    }
}
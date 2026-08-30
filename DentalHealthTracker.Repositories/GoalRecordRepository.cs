using DentalHealthTracker.Entities.Models;
using DentalHealthTracker.Repositories.Contracts;
using DentalHealthTracker.Repositories.Data;

namespace DentalHealthTracker.Repositories
{
    public class GoalRecordRepository : RepositoryBase<GoalRecord>, IGoalRecordRepository
    {
        public GoalRecordRepository(RepositoryContext context)
            :base(context)
        {
            
        }
    }
}
using DentalHealthTracker.Entities.Models;
using DentalHealthTracker.Repositories.Contracts;

namespace DentalHealthTracker.Services.Contracts
{
    public interface IGoalRecordService
    {
        IEnumerable<GoalRecord> GetAllGoalRecords(bool trackChanges);
        IEnumerable<GoalRecord> GetGoalRecordsByGoalId(int goalId, bool trackChanges); //GoalId ye göre GoalRecordları getir.
        IEnumerable<GoalRecord> GetGoalRecordsByUserId(int userId, bool trackChanges);
        GoalRecord? GetGoalRecordById(int id, bool trackChanges);
        void CreateGoalRecord(GoalRecord goalRecord);
        void UpdateGoalRecord(GoalRecord goalRecord);
        void DeleteGoalRecord(GoalRecord goalRecord);
        double GetCompletionRateByGoalId(int goalId);

    }
}
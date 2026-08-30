using System.Data.Common;
using System.Linq.Expressions;
using DentalHealthTracker.Entities.Models;
using DentalHealthTracker.Repositories.Contracts;
using DentalHealthTracker.Services.Contracts;

namespace DentalHealthTracker.Services
{
    public class GoalRecordManager : IGoalRecordService
    {
        private readonly IRepositoryManager _manager;

        public GoalRecordManager(IRepositoryManager manager)
        {
            _manager = manager;
        }

        public void CreateGoalRecord(GoalRecord goalRecord)
        {
            _manager.GoalRecord.Create(goalRecord);
            _manager.Save();
        }

        public void DeleteGoalRecord(GoalRecord goalRecord)
        {
            _manager.GoalRecord.Delete(goalRecord);
            _manager.Save();
        }

        public IEnumerable<GoalRecord> GetAllGoalRecords(bool trackChanges)
        {
            return _manager.GoalRecord.FindAll(trackChanges);
        }

        public GoalRecord? GetGoalRecordById(int id, bool trackChanges)
        {
            return _manager.GoalRecord.FindByCondition(
                g => g.GoalRecordId == id,
                trackChanges);
        }

        public IEnumerable<GoalRecord> GetGoalRecordsByGoalId(int goalId, bool trackChanges)
        {
            return _manager.GoalRecord.FindAll(trackChanges)
            .Where(g => g.GoalId == goalId);

        }

        public IEnumerable<GoalRecord> GetGoalRecordsByUserId(int userId, bool trackChanges)
        {
            return _manager.GoalRecord.FindAll(trackChanges)
            .Where(gr => gr.Goal.UserId == userId) //navigation property
            .ToList();
        }

        public void UpdateGoalRecord(GoalRecord goalRecord)
        {
            _manager.GoalRecord.Update(goalRecord);
            _manager.Save();
        }

        public double GetCompletionRateByGoalId(int goalId)
        {
            var records = GetGoalRecordsByGoalId(goalId, false).ToList();

            if (!records.Any())
                return 0;

            var completedRecords = records.Count(r => r.IsCompleted);

            return (double)completedRecords / records.Count * 100;
        }
    }
}
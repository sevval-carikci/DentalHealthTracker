using DentalHealthTracker.Repositories.Contracts;
using DentalHealthTracker.Repositories.Data;

namespace DentalHealthTracker.Repositories
{
    public class RepositoryManager : IRepositoryManager
    {
        private readonly RepositoryContext _context;
        private readonly IUserRepository _userRepository;
        private readonly IGoalRepository _goalRepository;
        private readonly IGoalRecordRepository _goalRecordRepository;
        private readonly IHealthNoteRepository _healthNoteRepository;
        private readonly ISuggestionRepository _suggestionRepository;

        public RepositoryManager(         //DI (program.cs)
            RepositoryContext context,
            IUserRepository userRepository,
            IGoalRepository goalRepository,
            IGoalRecordRepository goalRecordRepository,
            IHealthNoteRepository healthNoteRepository,
            ISuggestionRepository suggestionRepository)
        {
            _context = context;
            _userRepository = userRepository;
            _goalRepository = goalRepository;
            _goalRecordRepository = goalRecordRepository;
            _healthNoteRepository = healthNoteRepository;
            _suggestionRepository = suggestionRepository;
        }

        public IUserRepository User => _userRepository; //User istediğimde _userRepository ver.
        public IGoalRepository Goal => _goalRepository; //Goal istediğimde _goalRepository ver.
        public IGoalRecordRepository GoalRecord => _goalRecordRepository;
        public IHealthNoteRepository HealthNote => _healthNoteRepository; 
        public ISuggestionRepository Suggestion => _suggestionRepository;

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
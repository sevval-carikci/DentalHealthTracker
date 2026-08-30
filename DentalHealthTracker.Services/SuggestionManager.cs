using DentalHealthTracker.Entities.Models;
using DentalHealthTracker.Repositories.Contracts;
using DentalHealthTracker.Services.Contracts;

namespace DentalHealthTracker.Services
{
    public class SuggestionManager : ISuggestionService
    {
        private readonly IRepositoryManager _manager;

        public SuggestionManager(IRepositoryManager manager)
        {
            _manager = manager;
        }

        public void CreateSuggestion(Suggestion suggestion)
        {
            _manager.Suggestion.Create(suggestion);
            _manager.Save();
        }

        public void DeleteSuggestion(Suggestion suggestion)
        {
            _manager.Suggestion.Delete(suggestion);
            _manager.Save();
        }

        public IEnumerable<Suggestion> GetAllSuggestions(bool trackChanges)
        {
            return _manager.Suggestion.FindAll(trackChanges);
        }

        public Suggestion? GetSuggestionById(int id, bool trackChanges)
        {
            return _manager.Suggestion.FindByCondition(
                s => s.SuggestionId == id,
                trackChanges);
        }

        public void UpdateSuggestion(Suggestion suggestion)
        {
            _manager.Suggestion.Update(suggestion);
            _manager.Save();
        }
    }
}
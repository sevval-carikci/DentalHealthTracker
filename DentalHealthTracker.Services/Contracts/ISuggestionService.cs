using DentalHealthTracker.Entities.Models;
using DentalHealthTracker.Repositories.Contracts;

namespace DentalHealthTracker.Services.Contracts
{
    public interface ISuggestionService
    {
        IEnumerable<Suggestion> GetAllSuggestions(bool trackChanges);
        Suggestion? GetSuggestionById(int id, bool trackChanges);
        void CreateSuggestion(Suggestion suggestion);
        void UpdateSuggestion(Suggestion suggestion);
        void DeleteSuggestion(Suggestion suggestion);
    }
}
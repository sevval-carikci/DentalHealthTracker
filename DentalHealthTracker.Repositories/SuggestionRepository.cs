using DentalHealthTracker.Entities.Models;
using DentalHealthTracker.Repositories.Contracts;
using DentalHealthTracker.Repositories.Data;

namespace DentalHealthTracker.Repositories
{
    public class SuggestionRepository : RepositoryBase<Suggestion>, ISuggestionRepository
    {
        public SuggestionRepository(RepositoryContext context) : base(context)
        {
        }
    }
}
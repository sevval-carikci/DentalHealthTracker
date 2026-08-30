using DentalHealthTracker.Entities.Models;
using DentalHealthTracker.Repositories.Contracts;
using DentalHealthTracker.Repositories.Data;

namespace DentalHealthTracker.Repositories
{
    public class HealthNoteRepository : RepositoryBase<HealthNote>, IHealthNoteRepository
    {
        public HealthNoteRepository(RepositoryContext context)
            : base(context)
        {
        }
    }
}
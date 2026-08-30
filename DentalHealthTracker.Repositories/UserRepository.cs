using DentalHealthTracker.Entities.Models;
using DentalHealthTracker.Repositories.Contracts;
using DentalHealthTracker.Repositories.Data;

namespace DentalHealthTracker.Repositories
{
    public class UserRepository : RepositoryBase<User>, IUserRepository //metotları tekrar yazmadık base den miras aldık.
    {
        public UserRepository(RepositoryContext context)
            :base(context)
        {
            
        }
    }
}
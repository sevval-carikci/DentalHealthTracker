using DentalHealthTracker.Entities.Models;
using Microsoft.EntityFrameworkCore;
using DentalHealthTracker.Repositories.Contracts;
using DentalHealthTracker.Repositories.Data;

namespace DentalHealthTracker.Repositories.Data
{
    public class RepositoryContext : DbContext
    {
        public DbSet<User> Users {get; set; }
        public DbSet<Goal> Goals {get; set; }
        public DbSet<GoalRecord> GoalRecords {get; set; }
        public DbSet<HealthNote> HealthNotes {get; set; }
        public DbSet<Suggestion> Suggestions {get; set; }
        
        public RepositoryContext(DbContextOptions<RepositoryContext> options)
        : base(options)
        {
            
        }
    }
}
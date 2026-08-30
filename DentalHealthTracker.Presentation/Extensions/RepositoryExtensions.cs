using DentalHealthTracker.Repositories;
using DentalHealthTracker.Repositories.Contracts;

namespace DentalHealthTracker.Presentation.Extensions
{
    public static class RepositoryExtensions
    {
        public static void ConfigureRepositoryLayer(this IServiceCollection services)
        {
            services.AddScoped<IRepositoryManager, RepositoryManager>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IGoalRepository, GoalRepository>();
            services.AddScoped<IGoalRecordRepository, GoalRecordRepository>();
            services.AddScoped<IHealthNoteRepository, HealthNoteRepository>();
            services.AddScoped<ISuggestionRepository, SuggestionRepository>();
        }
    }
}
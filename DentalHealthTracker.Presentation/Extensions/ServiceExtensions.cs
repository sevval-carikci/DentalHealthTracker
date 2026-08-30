using DentalHealthTracker.Services;
using DentalHealthTracker.Services.Contracts;
using DentalHealthTracker.Services.Helpers;

namespace DentalHealthTracker.Presentation.Extensions
{
    public static class ServiceExtensions
    {
        public static void ConfigureServiceLayer(this IServiceCollection services)
        {
            services.AddScoped<IUserService, UserManager>();
            services.AddScoped<IGoalService, GoalManager>();
            services.AddScoped<IGoalRecordService, GoalRecordManager>();
            services.AddScoped<IHealthNoteService, HealthNoteManager>();
            services.AddScoped<ISuggestionService, SuggestionManager>();

            services.AddScoped<PasswordEncryptionHelper>();
            services.AddScoped<EmailHelper>();
        }
    }
}
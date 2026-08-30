using DentalHealthTracker.Entities.Models;

namespace DentalHealthTracker.Services.Contracts
{
    public interface IHealthNoteService
    {
        IEnumerable<HealthNote> GetAllHealthNotes(bool trackChanges);
        IEnumerable<HealthNote> GetHealthNotesByUserId(int userId, bool trackChanges);
        HealthNote? GetHealthNoteById(int id, bool trackChanges);
        void CreateHealthNote(HealthNote healthNote);
        void UpdateHealthNote(HealthNote healthNote);
        void DeleteHealthNote(HealthNote healthNote);
    }
}
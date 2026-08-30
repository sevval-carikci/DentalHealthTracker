using DentalHealthTracker.Entities.Models;
using DentalHealthTracker.Repositories.Contracts;
using DentalHealthTracker.Services.Contracts;

namespace DentalHealthTracker.Services
{
    public class HealthNoteManager : IHealthNoteService
    {
        private readonly IRepositoryManager _manager;

        public HealthNoteManager(IRepositoryManager manager)
        {
            _manager = manager;
        }

        public void CreateHealthNote(HealthNote healthNote)
        {
            _manager.HealthNote.Create(healthNote);
            _manager.Save();
        }

        public void DeleteHealthNote(HealthNote healthNote)
        {
            _manager.HealthNote.Delete(healthNote);
            _manager.Save();
        }

        public IEnumerable<HealthNote> GetAllHealthNotes(bool trackChanges)
        {
            return _manager.HealthNote.FindAll(trackChanges);
        }

        public HealthNote? GetHealthNoteById(int id, bool trackChanges)
        {
            return _manager.HealthNote.FindByCondition(
                h => h.HealthNoteId == id,
                trackChanges);
        }

        public IEnumerable<HealthNote> GetHealthNotesByUserId(int userId, bool trackChanges)
        {
            return _manager.HealthNote.FindAll(trackChanges)
            .Where(h => h.UserId == userId)
            .ToList();
        }

        public void UpdateHealthNote(HealthNote healthNote)
        {
            _manager.HealthNote.Update(healthNote);
            _manager.Save();
        }
    }
}
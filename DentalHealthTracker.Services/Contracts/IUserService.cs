using DentalHealthTracker.Entities.Models;

namespace DentalHealthTracker.Services.Contracts
{
    public interface IUserService
    {
        IEnumerable<User> GetAllUsers(bool trackChanges);
        User? GetUserById(int id, bool trackChanges);
        void CreateUser(User user);
        void UpdateUser(User user);
        void DeleteUser(User user);
        User? GetUserByEmail(string email, bool trackChanges);
        bool CheckPassword(string enteredPassword, string storedEncryptedPassword);
        void ChangePassword(int userId, string newPlainPassword);
    }
}
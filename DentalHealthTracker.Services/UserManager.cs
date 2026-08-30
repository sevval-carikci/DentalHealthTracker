using System.Runtime.CompilerServices;
using DentalHealthTracker.Entities.Models;
using DentalHealthTracker.Repositories.Contracts;
using DentalHealthTracker.Services.Contracts;
using DentalHealthTracker.Services.Helpers;

namespace DentalHealthTracker.Services
{
    public class UserManager : IUserService
    {
        private readonly IRepositoryManager _manager;
        private readonly PasswordEncryptionHelper _passwordHelper;
        private readonly EmailHelper _emailHelper;

        public UserManager(IRepositoryManager manager, PasswordEncryptionHelper passwordHelper, EmailHelper emailHelper)
        {
            _manager = manager;
            _passwordHelper = passwordHelper;
            _emailHelper = emailHelper;
        }
        public void CreateUser(User user)
        {
            var existingUser = _manager.User.FindByCondition(
                u => u.Email == user.Email,
                trackChanges: false);

            if (existingUser != null)
            {
                throw new InvalidOperationException("Bu e-posta adresi ile kayıtlı bir kullanıcı zaten mevcut.");
            }

            user.Password = _passwordHelper.Encrypt(user.Password); //parolayı şifreledim kaydettim.

            _manager.User.Create(user);
            _manager.Save();

            try
            {
                _emailHelper.SendWelcome(user.Email, user.FullName);
            }
            catch(Exception)
            {
            
            }
        }

        public void DeleteUser(User user)
        {
            _manager.User.Delete(user);
            _manager.Save();
        }

        public IEnumerable<User> GetAllUsers(bool trackChanges)
        {
            return _manager.User.FindAll(trackChanges);
        }

        public User? GetUserById(int id, bool trackChanges)
        {
            return _manager.User.FindByCondition(
                u => u.UserId == id,
                trackChanges);
        }

        public void UpdateUser(User user)
        {
            _manager.User.Update(user);
            _manager.Save();
        }
        public User? GetUserByEmail(string email, bool trackChanges)
        {
            return _manager.User.FindByCondition(
                u => u.Email == email,
                trackChanges);
        }

        public bool CheckPassword(string enteredPassword, string storedEncryptedPassword)
        {
            var encryptedEntered = _passwordHelper.Encrypt(enteredPassword);
            return encryptedEntered == storedEncryptedPassword;
        }

        public void ChangePassword(int userId, string newPlainPassword)
        {
            var user = _manager.User.FindByCondition(
                u => u.UserId == userId,
                trackChanges: true);  //userId si gelen user id ile eşleşen kullanıcıyı getir user olsun.(user nesne) 

            if (user is null)
                throw new InvalidOperationException("Kullanıcı bulunamadı.");

            user.Password = _passwordHelper.Encrypt(newPlainPassword); //yeni şifreyi şifreleyip güncelledi.
            _manager.Save(); //kaydet.
        }
    }
}
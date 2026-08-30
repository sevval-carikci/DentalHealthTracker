using DentalHealthTracker.Entities.Models;
using DentalHealthTracker.Presentation.Filters;
using DentalHealthTracker.Presentation.ViewModels;
using DentalHealthTracker.Services.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace DentalHealthTracker.Presentation.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [ServiceFilter(typeof(LoginRequiredFilter))]
        [HttpGet]
        public IActionResult Index()
        {
            var users = _userService.GetAllUsers(false);
            return View(users);
        }

        [ServiceFilter(typeof(RedirectIfAuthenticatedFilter))]
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) // form doğru doldurulmadıysa tekrar user modeli döndür.
                return View(model);

            var user = new User
            {
                FullName = model.FullName,
                Email = model.Email,
                Password = model.Password,
                BirthDate = model.BirthDate,
                CreatedDate = DateTime.Now,
            };

            try
            {
                _userService.CreateUser(user); //başarılı
            }

            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("Email", ex.Message);
                return View(model);
            }
            return RedirectToAction("Index"); //index sayfasına yönlendirildi.
        }

        [ServiceFilter(typeof(RedirectIfAuthenticatedFilter))]
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = _userService.GetUserByEmail(model.Email, false);

            if (user is null)
            {
                ModelState.AddModelError("Email", "Bu e-posta adresine kayıtlı bir kullanıcı bulunamadı.");
                return View(model);
            }

            if (!_userService.CheckPassword(model.Password, user.Password))//sifre doğru değilse(!)
            {
                ModelState.AddModelError("Password", "Parola hatalı.");
                return View(model);
            }

            HttpContext.Session.SetInt32("UserId", user.UserId);
            HttpContext.Session.SetString("UserFullName", user.FullName);

            return RedirectToAction("Index", "Home");
        }

        [ServiceFilter(typeof(RedirectIfAuthenticatedFilter))]
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = _userService.GetUserByEmail(model.Email, false);

            if (user is null)
            {
                ModelState.AddModelError("Email", "Bu e-posta adresine kayıtlı bir kullanıcı bulunamadı.");
                return View(model);
            }

            TempData["ResetEmail"] = model.Email;
            return RedirectToAction("ResetPassword");
        }

        [ServiceFilter(typeof(RedirectIfAuthenticatedFilter))]
        [HttpGet]
        public IActionResult ResetPassword()
        {
            if (TempData["ResetEmail"] is null)
                return RedirectToAction("ForgotPassword");

            TempData.Keep("ResetEmail");
            return View();
        }

        [HttpPost]
        public IActionResult ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var email = TempData["ResetEmail"] as string;

            if (email is null)
                return RedirectToAction("ForgotPassword");

            var user = _userService.GetUserByEmail(email, false);
            if (user is null)
                return RedirectToAction("ForgotPassword");

            _userService.ChangePassword(user.UserId, model.NewPassword);

            return RedirectToAction("Login");
        }


        [ServiceFilter(typeof(LoginRequiredFilter))]
        [HttpGet]
        public IActionResult Edit(int id) //id ye göre getir
        {
            var user = _userService.GetUserById(id, true);

            if (user is null)
                return NotFound();

            return View(user);
        }

        [ServiceFilter(typeof(LoginRequiredFilter))]
        [HttpPost]
        public IActionResult Edit(User user) //güncelle
        {
            if (!ModelState.IsValid) //forma uygunluğunu kontrol et.
                return View(user);

            _userService.UpdateUser(user);
            return RedirectToAction("Index");
        }

        [ServiceFilter(typeof(LoginRequiredFilter))]
        [HttpGet]
        public IActionResult Delete(int id) //id ye göre getir
        {
            var user = _userService.GetUserById(id, false);

            if (user is null)
                return NotFound();

            return View(user);
        }

        [ServiceFilter(typeof(LoginRequiredFilter))]
        [HttpPost]
        public IActionResult Delete(User user) //sil
        {
            _userService.DeleteUser(user);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        [ServiceFilter(typeof(LoginRequiredFilter))]
        [HttpGet]
        public IActionResult Profile()
        {
            var userId = HttpContext.Session.GetInt32("UserId")!.Value;
            var user = _userService.GetUserById(userId, false);

            if (user is null)
                return NotFound();

            var model = new ProfileViewModel
            {
                FullName = user.FullName,
                Email = user.Email,
                BirthDate = user.BirthDate,

            };

            return View(model);
        }

        [ServiceFilter(typeof(LoginRequiredFilter))]
        [HttpPost]
        public IActionResult Profile(ProfileViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (!string.IsNullOrEmpty(model.NewPassword) || !string.IsNullOrEmpty(model.ConfirmNewPassword))
            {
                if (model.NewPassword != model.ConfirmNewPassword)
                {
                    ModelState.AddModelError("Confirm Password", "Parolalar eşleşmiyor.");
                    return View(model);
                }
            }

            var userId = HttpContext.Session.GetInt32("UserId")!.Value;
            var user = _userService.GetUserById(userId, true);

            if (user is null)
                return NotFound();

            if (user.Email != model.Email)
            {
                var existingUser = _userService.GetUserByEmail(model.Email, false);
                if (existingUser != null && existingUser.UserId != user.UserId)
                {
                    ModelState.AddModelError("Email", "Bu e-posta adresi başka bir kullanıcı tarafından kullanılıyor.");
                    return View(model);
                }
            }

            user.FullName = model.FullName;
            user.Email = model.Email;
            user.BirthDate = model.BirthDate;

            _userService.UpdateUser(user);

            if (!string.IsNullOrEmpty(model.NewPassword))
            {
                _userService.ChangePassword(user.UserId, model.NewPassword);
            }

            HttpContext.Session.SetString("UserFullName", user.FullName); // Ana Sayfa'daki isim de güncellensin

            return RedirectToAction("Index", "Home");

        }
    }
}
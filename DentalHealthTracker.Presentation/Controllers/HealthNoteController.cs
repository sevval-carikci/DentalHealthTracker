using DentalHealthTracker.Entities.Models;
using DentalHealthTracker.Services.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using DentalHealthTracker.Presentation.Filters;

namespace DentalHealthTracker.Presentation.Controllers
{
    [ServiceFilter(typeof(LoginRequiredFilter))]
    public class HealthNoteController : Controller
    {
        private readonly IHealthNoteService _healthNoteService;
        private readonly IWebHostEnvironment _environment;

        public HealthNoteController(IHealthNoteService healthNoteService, IWebHostEnvironment environment)
        {
            _healthNoteService = healthNoteService;
            _environment = environment;
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(HealthNote healthNote, IFormFile image)
        {
            if (image != null && image.Length > 0)
            {
                var uploadsFolder = Path.Combine(
                    _environment.WebRootPath,
                    "uploads");

                var fileName = Guid.NewGuid().ToString()
                                 + Path.GetExtension(image.FileName);

                var filePath = Path.Combine(
                    uploadsFolder,
                    fileName);

                using (var stream = new FileStream(
                    filePath,
                    FileMode.Create))
                {
                    image.CopyTo(stream);
                }

                healthNote.ImagePath = "/uploads/" + fileName;
            }

            var userId = HttpContext.Session.GetInt32("UserId")!.Value;
            healthNote.UserId = userId;
            healthNote.CreatedDate = DateTime.Now;

            _healthNoteService.CreateHealthNote(healthNote);
            return RedirectToAction("Index", "DentalHealth");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var healthNote = _healthNoteService.GetHealthNoteById(id, true);

            if (healthNote is null)
                return NotFound();

            var userId = HttpContext.Session.GetInt32("UserId")!.Value;
            if (healthNote.UserId != userId)
                return Forbid();

            return View(healthNote);
        }

        [HttpPost]
        public IActionResult Edit(HealthNote healthNote, IFormFile image)
        {
            var userId = HttpContext.Session.GetInt32("UserId")!.Value;
            if (healthNote.UserId != userId)
                return Forbid();

            if (image != null && image.Length > 0)
            {
                var uploadsFolder = Path.Combine(
                    _environment.WebRootPath,
                    "uploads");

                var fileName = Guid.NewGuid().ToString()
                                 + Path.GetExtension(image.FileName);

                var filePath = Path.Combine(
                    uploadsFolder,
                    fileName);

                using (var stream = new FileStream(
                    filePath,
                    FileMode.Create))
                {
                    image.CopyTo(stream);
                }

                healthNote.ImagePath = "/uploads/" + fileName;
            }

            _healthNoteService.UpdateHealthNote(healthNote);

            return RedirectToAction("Index", "DentalHealth");
        }

        [HttpGet]
        public IActionResult Delete(int id) //id ye göre getir
        {
            var healthNote = _healthNoteService.GetHealthNoteById(id, false);

            if (healthNote is null)
                return NotFound();

            var userId = HttpContext.Session.GetInt32("UserId")!.Value;
            if (healthNote.UserId != userId)
                return Forbid();

            return View(healthNote);
        }

        [HttpPost]
        public IActionResult Delete(HealthNote healthNote)
        {
            var userId = HttpContext.Session.GetInt32("UserId")!.Value;
            if (healthNote.UserId != userId)
                return Forbid();
            
            if (!string.IsNullOrEmpty(healthNote.ImagePath))
            {
                var filePath = Path.Combine(
                    _environment.WebRootPath,
                    healthNote.ImagePath.TrimStart('/')
                        .Replace("/", Path.DirectorySeparatorChar.ToString()));

                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }

            _healthNoteService.DeleteHealthNote(healthNote);

            return RedirectToAction("Index", "DentalHealth");
        }
    }
}
using DentalHealthTracker.Entities.Models;
using DentalHealthTracker.Presentation.Filters;
using DentalHealthTracker.Services.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace DentalHealthTracker.Presentation.Controllers
{
    [ServiceFilter(typeof(LoginRequiredFilter))] 
    public class SuggestionController : Controller
    {
        private readonly ISuggestionService _suggestionService;

        public SuggestionController(ISuggestionService suggestionService)
        {
            _suggestionService = suggestionService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var suggestion = _suggestionService.GetAllSuggestions(false);
            return View(suggestion);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Suggestion suggestion)
        {
            if (!ModelState.IsValid) 
                return View(suggestion);

            _suggestionService.CreateSuggestion(suggestion); //başarılı
            return RedirectToAction("Index"); //index sayfasına yönlendirildi.
        }

        [HttpGet]
        public IActionResult Edit(int id) //id ye göre getir
        {
            var suggestion = _suggestionService.GetSuggestionById(id, true);

            if(suggestion is null)
                return NotFound();

            return View(suggestion);
        }

        [HttpPost]
        public IActionResult Edit(Suggestion suggestion) //güncelle
        {
            if (!ModelState.IsValid) //forma uygunluğunu kontrol et.
                return View(suggestion);

            _suggestionService.UpdateSuggestion(suggestion);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id) //id ye göre getir
        {
            var suggestion = _suggestionService.GetSuggestionById(id, false);
            
            if(suggestion is null)
                return NotFound();
            
            return View(suggestion);
        }

        [HttpPost]
        public IActionResult Delete(Suggestion suggestion) //sil
        {
            _suggestionService.DeleteSuggestion(suggestion);
            return RedirectToAction("Index");
        }
    }
}
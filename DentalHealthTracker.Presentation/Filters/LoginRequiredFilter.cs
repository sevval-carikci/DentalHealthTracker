using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DentalHealthTracker.Presentation.Filters
{
    public class LoginRequiredFilter : IActionFilter
    {
         public void OnActionExecuting(ActionExecutingContext context)
        {
            var userId = context.HttpContext.Session.GetInt32("UserId");

            if (userId is null)
            {
                context.Result = new RedirectToActionResult("Login", "User", null);
            }
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            // action çalıştıktan sonra yapılacak bir şey yok, boş bırakıyoruz
        }
    }
}
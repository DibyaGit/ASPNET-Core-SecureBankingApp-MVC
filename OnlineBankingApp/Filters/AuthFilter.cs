using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace OnlineBankingApp.Filters
{
    // The ": ActionFilterAttribute" part tells C# that this class is officially a "Filter" (a bouncer)
    public class AuthFilter : ActionFilterAttribute
    {
        // This method runs exactly WHEN the user tries to access a webpage, BEFORE the page loads.
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            // 1. We ask the security guard to check for a sticky note (Session) named "Username"
            var loggedInUser = context.HttpContext.Session.GetString("Username");

            // 2. Is the sticky note missing or empty?
            if (string.IsNullOrEmpty(loggedInUser))
            {
                // 3. Kick them out! Redirect them to the "Login" page in the "Account" controller.
                context.Result = new RedirectToActionResult("Login", "Account", null);
            }

            // 4. If they DO have the sticky note, let them pass through normally.
            base.OnActionExecuting(context);
        }
    }
}
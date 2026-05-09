using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics; // We need this to write to the Visual Studio Output window

namespace OnlineBankingApp.Filters
{
    // This is our Security Camera!
    public class LogActionFilter : ActionFilterAttribute
    {
        // This runs right before a webpage loads
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            // 1. Figure out which page (Action) and section (Controller) the user is visiting
            var controllerName = context.RouteData.Values["controller"];
            var actionName = context.RouteData.Values["action"];

            // 2. See who is doing it (if they don't have a sticky note yet, call them "Guest")
            var username = context.HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
            {
                username = "Guest";
            }

            // 3. Get the exact current time
            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            // 4. Write it down in our "journal" (The Visual Studio Output Window)
            Debug.WriteLine($"[BANK LOG] Time: {timestamp} | User: {username} | Visited: {controllerName}/{actionName}");

            // 5. Let the user continue to the page normally
            base.OnActionExecuting(context);
        }
    }
}
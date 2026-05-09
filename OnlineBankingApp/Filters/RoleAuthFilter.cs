using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace OnlineBankingApp.Filters
{
    // This is our VIP Bouncer!
    public class RoleAuthFilter : ActionFilterAttribute
    {
        private readonly string _requiredRole;

        // When we hire this bouncer, we tell him EXACTLY who is allowed in (like "Admin")
        public RoleAuthFilter(string requiredRole)
        {
            _requiredRole = requiredRole;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            // 1. Look at the user's "Role" sticky note
            var userRole = context.HttpContext.Session.GetString("Role");

            // 2. Does their role match the required role?
            if (userRole != _requiredRole)
            {
                // 3. If they aren't the right role, kick them to an "Access Denied" page!
                context.Result = new RedirectToActionResult("AccessDenied", "Account", null);
            }

            // 4. If they DO match, let them through
            base.OnActionExecuting(context);
        }
    }
}
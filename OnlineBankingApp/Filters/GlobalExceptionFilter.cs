using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics; // For our Output window

namespace OnlineBankingApp.Filters
{
    // This is our Safety Net! Notice it uses "ExceptionFilterAttribute" this time.
    public class GlobalExceptionFilter : ExceptionFilterAttribute
    {
        // This method ONLY runs if something in the app crashes (throws an Exception).
        public override void OnException(ExceptionContext context)
        {
            // 1. Write the error down in our secret Output Window so we can fix it later
            Debug.WriteLine($"[EMERGENCY LOG] The app crashed! Reason: {context.Exception.Message}");

            // 2. Tell Visual Studio: "I caught the acrobat, don't show the scary crash screen."
            context.ExceptionHandled = true;

            // 3. Send the user to a friendly, safe web page instead.
            context.Result = new ViewResult
            {
                ViewName = "CustomError" // We are about to create this page!
            };
        }
    }
}
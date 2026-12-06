using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace StudentGradeTrackerMVCFinalExam.Filters
{
    // FR1 - Access to the application is granted only after a successful login.
    // Any controller or action marked with [AuthFilter] redirects to the
    // login page when nobody is logged in. Actions marked [AllowAnonymous]
    // (for example the error page) are skipped.
    public class AuthFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            bool allowAnonymous = context.ActionDescriptor.EndpointMetadata
                .OfType<AllowAnonymousAttribute>().Any();

            if (!allowAnonymous && context.HttpContext.Session.GetString("Username") == null)
                context.Result = new RedirectToActionResult("Login", "Account", null);
        }
    }
}

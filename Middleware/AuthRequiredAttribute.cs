using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MVCbase.NET.Middleware
{
    /// <summary>
    /// Auth guard filter - mirrors PHP's Middleware::requireAuth().
    /// Redirects unauthenticated users to the login page.
    /// Usage: [AuthRequired] on controller or action.
    /// </summary>
    public class AuthRequiredAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var session = context.HttpContext.Session;
            if (session.GetString("user_id") == null)
            {
                context.Result = new RedirectToActionResult("Login", "User", null);
            }
        }
    }
}

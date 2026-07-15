using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MVCbase.NET.Middleware
{
    /// <summary>
    /// Admin guard filter - mirrors PHP's Middleware::requireAdmin() and Roles::requireAdmin().
    /// Redirects non-admin users to the home page.
    /// Usage: [AdminRequired] on controller or action.
    /// </summary>
    public class AdminRequiredAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var session = context.HttpContext.Session;
            if (session.GetString("user_role") != "admin")
            {
                context.Result = new RedirectToActionResult("Index", "Home", null);
            }
        }
    }
}

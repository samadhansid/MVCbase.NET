using Microsoft.AspNetCore.Mvc;
using MVCbase.NET.Middleware;

namespace MVCbase.NET.Controllers
{
    /// <summary>
    /// Admin controller - mirrors PHP's app/controllers/AdminController.php.
    /// Protected by [AdminRequired] which mirrors Roles::requireAdmin().
    /// </summary>
    [AdminRequired]
    public class AdminController : Controller
    {
        /// <summary>
        /// Admin dashboard - mirrors AdminController::dashboard()
        /// </summary>
        public IActionResult Dashboard()
        {
            return View();
        }
    }
}

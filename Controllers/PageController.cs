using Microsoft.AspNetCore.Mvc;

namespace MVCbase.NET.Controllers
{
    /// <summary>
    /// Page controller - stub for the routes defined in PHP's routes.php:
    /// 'about' => PageController::about
    /// 'contact' => PageController::contact
    /// </summary>
    public class PageController : Controller
    {
        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }
    }
}

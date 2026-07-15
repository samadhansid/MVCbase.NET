using Microsoft.AspNetCore.Mvc;
using MVCbase.NET.Services;

namespace MVCbase.NET.Controllers
{
    /// <summary>
    /// Home controller - mirrors PHP's app/controllers/HomeController.php.
    /// Handles the home page and error pages.
    /// </summary>
    public class HomeController : Controller
    {
        private readonly LoggerService _logger;

        public HomeController(LoggerService logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Home page - mirrors HomeController::index()
        /// </summary>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Error handler - mirrors PHP's error views (404.php, 500.php).
        /// Handles both 404 and 500 errors with appropriate views.
        /// </summary>
        [Route("Home/Error/{statusCode?}")]
        public IActionResult Error(int? statusCode = null)
        {
            if (statusCode == 404)
            {
                Response.StatusCode = 404;
                return View("Error404");
            }

            Response.StatusCode = statusCode ?? 500;
            return View("Error500");
        }
    }
}

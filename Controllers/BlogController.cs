using Microsoft.AspNetCore.Mvc;

namespace MVCbase.NET.Controllers
{
    /// <summary>
    /// Blog controller - stub for the routes defined in PHP's routes.php:
    /// 'blog' => BlogController::index
    /// 'blog/post' => BlogController::showPost
    /// </summary>
    public class BlogController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult ShowPost(int? id)
        {
            return View();
        }
    }
}

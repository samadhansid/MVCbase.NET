using Microsoft.AspNetCore.Mvc;
using MVCbase.NET.Middleware;
using MVCbase.NET.Services;
using MVCbase.NET.ViewModels;

namespace MVCbase.NET.Controllers
{
    /// <summary>
    /// User controller - mirrors PHP's app/controllers/UserController.php.
    /// Handles login, registration, profile, and logout.
    /// The PHP version was incomplete/malformed - this is the proper implementation.
    /// </summary>
    public class UserController : Controller
    {
        private readonly AuthService _auth;
        private readonly NotificationService _notifications;

        public UserController(AuthService auth, NotificationService notifications)
        {
            _auth = auth;
            _notifications = notifications;
        }

        /// <summary>
        /// GET /User/Login - displays login form.
        /// Mirrors the route: 'user/login' => UserController::login
        /// </summary>
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        /// <summary>
        /// POST /User/Login - processes login form.
        /// Mirrors Auth::login($email, $password) from Auth.php.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (_auth.Login(model.Email, model.Password))
            {
                _notifications.Add("success", "Login successful!");
                return RedirectToAction("Index", "Home");
            }

            _notifications.Add("error", "Invalid email or password.");
            return View(model);
        }

        /// <summary>
        /// GET /User/Register - displays registration form.
        /// Mirrors the route: 'user/register' => UserController::register
        /// </summary>
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        /// <summary>
        /// POST /User/Register - processes registration form.
        /// Mirrors the Notifications::add() calls from the PHP UserController.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (_auth.Register(model.Name, model.Email, model.Password))
            {
                _notifications.Add("success", "Registration completed successfully!");
                return RedirectToAction("Login");
            }

            _notifications.Add("error", "Error during registration. Email may already be in use.");
            return View(model);
        }

        /// <summary>
        /// GET /User/Profile - displays user profile (protected).
        /// Mirrors the route: 'user/profile' => UserController::profile
        /// [AuthRequired] mirrors Middleware::requireAuth()
        /// </summary>
        [AuthRequired]
        public IActionResult Profile()
        {
            var user = _auth.GetUser();
            if (user == null) return RedirectToAction("Login");

            var model = new ProfileViewModel
            {
                Name = user.Name,
                Email = user.Email,
                Role = user.Role
            };
            return View(model);
        }

        /// <summary>
        /// POST /User/Logout - logs out the user.
        /// Mirrors Auth::logout() from Auth.php.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            _auth.Logout();
            _notifications.Add("success", "You have been logged out.");
            return RedirectToAction("Login");
        }
    }
}

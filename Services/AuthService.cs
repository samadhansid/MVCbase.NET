using MVCbase.NET.Data;
using MVCbase.NET.Models;

namespace MVCbase.NET.Services
{
    /// <summary>
    /// Authentication service - mirrors PHP's core/Auth.php.
    /// Handles login, logout, and session-based user tracking.
    /// Uses BCrypt for password verification (same as PHP's password_verify).
    /// </summary>
    public class AuthService
    {
        private readonly AppDbContext _db;
        private readonly IHttpContextAccessor _http;

        public AuthService(AppDbContext db, IHttpContextAccessor http)
        {
            _db = db;
            _http = http;
        }

        /// <summary>
        /// Login user - mirrors Auth::login($email, $password)
        /// Verifies credentials and stores user info in session.
        /// </summary>
        public bool Login(string email, string password)
        {
            var user = _db.Users.FirstOrDefault(u => u.Email == email);
            if (user != null && BCrypt.Net.BCrypt.Verify(password, user.Password))
            {
                var session = _http.HttpContext!.Session;
                session.SetString("user_id", user.Id.ToString());
                session.SetString("user_email", user.Email);
                session.SetString("user_role", user.Role);
                session.SetString("user_name", user.Name);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Check if a user is logged in - mirrors Auth::isLoggedIn()
        /// </summary>
        public bool IsLoggedIn()
        {
            return _http.HttpContext!.Session.GetString("user_id") != null;
        }

        /// <summary>
        /// Logout user - mirrors Auth::logout()
        /// Clears all session data.
        /// </summary>
        public void Logout()
        {
            _http.HttpContext!.Session.Clear();
        }

        /// <summary>
        /// Get current logged-in user - mirrors Auth::getUser()
        /// Returns null if not logged in.
        /// </summary>
        public User? GetUser()
        {
            var userId = _http.HttpContext!.Session.GetString("user_id");
            if (userId == null) return null;
            return _db.Users.Find(int.Parse(userId));
        }

        /// <summary>
        /// Register a new user with BCrypt password hashing.
        /// mirrors password_hash($password, PASSWORD_BCRYPT) in PHP.
        /// </summary>
        public bool Register(string name, string email, string password, string role = "user")
        {
            // Check if email already exists
            if (_db.Users.Any(u => u.Email == email))
            {
                return false;
            }

            var user = new User
            {
                Name = name,
                Email = email,
                Password = BCrypt.Net.BCrypt.HashPassword(password),
                Role = role
            };

            _db.Users.Add(user);
            _db.SaveChanges();
            return true;
        }
    }
}

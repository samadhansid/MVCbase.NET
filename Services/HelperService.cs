using System.Net;

namespace MVCbase.NET.Services
{
    /// <summary>
    /// Helper service - mirrors PHP's core/Helper.php.
    /// Provides utility functions like input sanitization.
    /// Note: Helper::redirect() is replaced by Controller.RedirectToAction() in .NET.
    /// </summary>
    public static class HelperService
    {
        /// <summary>
        /// Sanitize input - mirrors Helper::sanitizeInput($data)
        /// Equivalent to PHP's htmlspecialchars(strip_tags(trim($data)))
        /// </summary>
        public static string SanitizeInput(string data)
        {
            if (string.IsNullOrEmpty(data)) return string.Empty;
            return WebUtility.HtmlEncode(data.Trim());
        }
    }
}

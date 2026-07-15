using System.Text.Json;

namespace MVCbase.NET.Services
{
    /// <summary>
    /// Notification service - mirrors PHP's core/Notifications.php.
    /// Stores temporary flash messages in session that persist for one request.
    /// Uses session storage (like PHP's $_SESSION['notifications']).
    /// </summary>
    public class NotificationService
    {
        private readonly IHttpContextAccessor _http;
        private const string SessionKey = "notifications";

        public NotificationService(IHttpContextAccessor http)
        {
            _http = http;
        }

        /// <summary>
        /// Add a notification - mirrors Notifications::add($type, $message)
        /// Types: "success", "error", "warning", "info"
        /// </summary>
        public void Add(string type, string message)
        {
            var notifications = GetFromSession();
            notifications.Add(new NotificationItem { Type = type, Message = message });
            SaveToSession(notifications);
        }

        /// <summary>
        /// Get and remove all notifications - mirrors Notifications::get()
        /// Returns the list and clears it from session (flash behavior).
        /// </summary>
        public List<NotificationItem> Get()
        {
            var notifications = GetFromSession();
            _http.HttpContext!.Session.Remove(SessionKey);
            return notifications;
        }

        private List<NotificationItem> GetFromSession()
        {
            var json = _http.HttpContext!.Session.GetString(SessionKey);
            if (string.IsNullOrEmpty(json)) return new List<NotificationItem>();
            return JsonSerializer.Deserialize<List<NotificationItem>>(json) ?? new List<NotificationItem>();
        }

        private void SaveToSession(List<NotificationItem> notifications)
        {
            var json = JsonSerializer.Serialize(notifications);
            _http.HttpContext!.Session.SetString(SessionKey, json);
        }
    }

    /// <summary>
    /// Represents a single notification message.
    /// Mirrors the PHP array: ['type' => $type, 'message' => $message]
    /// </summary>
    public class NotificationItem
    {
        public string Type { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}

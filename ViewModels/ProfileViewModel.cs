namespace MVCbase.NET.ViewModels
{
    /// <summary>
    /// Profile page view model - displays logged-in user info.
    /// </summary>
    public class ProfileViewModel
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}

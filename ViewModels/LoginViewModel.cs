using System.ComponentModel.DataAnnotations;

namespace MVCbase.NET.ViewModels
{
    /// <summary>
    /// Login form view model - mirrors the PHP login form fields.
    /// </summary>
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        public string Password { get; set; } = string.Empty;
    }
}

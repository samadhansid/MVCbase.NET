using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVCbase.NET.Models
{
    /// <summary>
    /// User entity - mirrors the PHP 'utenti' table.
    /// Columns: id, name, email, password (BCrypt hashed), role (admin|editor|user)
    /// </summary>
    [Table("users")]
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Role { get; set; } = "user"; // "admin" | "editor" | "user"
    }
}

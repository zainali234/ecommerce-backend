using System.ComponentModel.DataAnnotations;

namespace EcommercApi.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Role { get; set; } = "user"; // "user" or "admin"

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
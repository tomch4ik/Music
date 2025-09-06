using System.ComponentModel.DataAnnotations;

namespace Music.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required] public string Username { get; set; }
        [Required] public string PasswordHash { get; set; }
        [Required] public string Email { get; set; }

        public bool IsActive { get; set; } = false;
        public string Role { get; set; } = "User";  
    }
}

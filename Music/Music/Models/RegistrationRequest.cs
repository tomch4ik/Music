using System.ComponentModel.DataAnnotations;

namespace Music.Models
{
    public class RegistrationRequest
    {
        public int Id { get; set; }

        [Required] public string Username { get; set; }
        [Required] public string PasswordHash { get; set; }
        [Required] public string Email { get; set; }

        public string Status { get; set; } = "Pending"; 
    }
}

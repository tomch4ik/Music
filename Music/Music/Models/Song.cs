using System.ComponentModel.DataAnnotations;

namespace Music.Models
{
    public class Song
    {
        public int Id { get; set; }

        [Required] public string Title { get; set; }
        [Required] public string FilePath { get; set; } 

        public int GenreId { get; set; }
        public Genre Genre { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public DateTime UploadDate { get; set; } = DateTime.Now;
    }
}

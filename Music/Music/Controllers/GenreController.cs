using Microsoft.AspNetCore.Mvc;
using Music.Models;
using System.Linq;

namespace Music.Controllers
{
    public class GenreController : Controller
    {
        private readonly MusicContext _context;

        public GenreController(MusicContext context)
        {
            _context = context;
        }

        public IActionResult List()
        {
            var genres = _context.Genres.ToList();
            return View(genres);
        }

        public IActionResult Details(int id)
        {
            var genre = _context.Genres.FirstOrDefault(g => g.Id == id);
            if (genre == null) return NotFound();

            var songs = _context.Songs.Where(s => s.GenreId == id).ToList();
            ViewBag.Genre = genre;
            return View(songs);
        }
    }
}

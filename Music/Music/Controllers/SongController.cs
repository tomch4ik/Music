using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Music.Models;
using System.IO;

namespace Music.Controllers
{
    public class SongController : Controller
    {
        private readonly MusicContext _context;
        private readonly IWebHostEnvironment _env;

        public SongController(MusicContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public IActionResult Index()
        {
            var songs = _context.Songs
                .Include(s => s.User)  
                .Include(s => s.Genre)  
                .OrderByDescending(s => s.UploadDate)
                .ToList();

            return View(songs);
        }
        [HttpGet]
        public IActionResult AddSong()
        {
            var sid = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(sid)) return RedirectToAction("Login", "Account");

            ViewBag.Genres = _context.Genres.ToList();
            return View();
        }
        [HttpPost]
        public IActionResult AddSong(string title, int genreId, IFormFile file)
        {
            var sid = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(sid)) return RedirectToAction("Login", "Account");

            if (file != null && file.Length > 0 && !string.IsNullOrWhiteSpace(title))
            {
                string uploads = Path.Combine(_env.WebRootPath, "uploads");
                if (!Directory.Exists(uploads))
                {
                    Directory.CreateDirectory(uploads);
                }

                string ext = Path.GetExtension(file.FileName);
                string fileName = $"{Path.GetFileNameWithoutExtension(file.FileName)}_{Guid.NewGuid()}{ext}";
                string fullPath = Path.Combine(uploads, fileName);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    file.CopyTo(stream);
                }

                int userId = int.Parse(sid);

                var song = new Song
                {
                    Title = title,
                    FilePath = "/uploads/" + fileName,
                    GenreId = genreId,
                    UserId = userId,
                    UploadDate = DateTime.Now
                };

                _context.Songs.Add(song);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.Genres = _context.Genres.ToList();
            ModelState.AddModelError("", "Ошибка при загрузке файла или заполнении полей.");
            return View();
        }
        public IActionResult Download(int id)
        {
            var sid = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(sid)) return RedirectToAction("Login", "Account");

            var song = _context.Songs.FirstOrDefault(s => s.Id == id);
            if (song == null) return NotFound();

            var filePath = Path.Combine(_env.WebRootPath, song.FilePath.TrimStart('/'));
            if (!System.IO.File.Exists(filePath)) return NotFound();

            var contentType = "audio/mpeg";
            var fileName = Path.GetFileName(filePath);

            return PhysicalFile(filePath, contentType, fileName);
        }
    }
}

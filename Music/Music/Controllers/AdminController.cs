using Microsoft.AspNetCore.Mvc;
using Music.Models;
using System.Linq;
using Microsoft.AspNetCore.Http;

namespace Music.Controllers
{
    public class AdminController : Controller
    {
        private readonly MusicContext _context;

        public AdminController(MusicContext context)
        {
            _context = context;
        }

        private bool IsAdmin()
        {
            var role = HttpContext.Session.GetString("Role");
            return role == "Admin";
        }

        public IActionResult Requests()
        {
            if (!IsAdmin()) return Forbid();

            var requests = _context.RegistrationRequests.ToList();
            return View(requests);
        }

        public IActionResult Approve(int id)
        {
            if (!IsAdmin()) return Forbid();

            var req = _context.RegistrationRequests.Find(id);
            if (req != null)
            {
                var user = new User
                {
                    Username = req.Username,
                    Email = req.Email,
                    PasswordHash = req.PasswordHash,
                    IsActive = true,
                    Role = "User"
                };
                _context.Users.Add(user);
                _context.RegistrationRequests.Remove(req);
                _context.SaveChanges();
            }
            return RedirectToAction("Requests");
        }

        public IActionResult Users()
        {
            if (!IsAdmin()) return Forbid();
            var users = _context.Users.ToList();
            return View(users);
        }

        public IActionResult DeleteUser(int id)
        {
            if (!IsAdmin()) return Forbid();
            var user = _context.Users.Find(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
            }
            return RedirectToAction("Users");
        }

        [HttpGet]
        public IActionResult Genres()
        {
            if (!IsAdmin()) return Forbid();
            var genres = _context.Genres.ToList();
            return View(genres);
        }

        [HttpPost]
        public IActionResult AddGenre(string name)
        {
            if (!IsAdmin()) return Forbid();
            if (!string.IsNullOrWhiteSpace(name))
            {
                _context.Genres.Add(new Genre { Name = name });
                _context.SaveChanges();
            }
            return RedirectToAction("Genres");
        }

        public IActionResult DeleteGenre(int id)
        {
            if (!IsAdmin()) return Forbid();
            var g = _context.Genres.Find(id);
            if (g != null)
            {
                _context.Genres.Remove(g);
                _context.SaveChanges();
            }
            return RedirectToAction("Genres");
        }

        public IActionResult Songs()
        {
            if (!IsAdmin()) return Forbid();
            var songs = _context.Songs.ToList();
            return View(songs);
        }

        public IActionResult DeleteSong(int id)
        {
            if (!IsAdmin()) return Forbid();
            var song = _context.Songs.Find(id);
            if (song != null)
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", song.FilePath.TrimStart('/'));
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }

                _context.Songs.Remove(song);
                _context.SaveChanges();
            }
            return RedirectToAction("Songs");
        }
    }
}

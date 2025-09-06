using Microsoft.AspNetCore.Mvc;
using Music.Models;
using System.Linq;
using Microsoft.AspNetCore.Http;

namespace Music.Controllers
{
    public class AccountController : Controller
    {
        private readonly MusicContext _context;

        public AccountController(MusicContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public IActionResult Register(RegistrationRequest model)
        {
            if (!ModelState.IsValid) return View(model);
            var req = new RegistrationRequest
            {
                Username = model.Username,
                Email = model.Email,
                PasswordHash = model.PasswordHash,
                Status = "Pending"
            };
            _context.RegistrationRequests.Add(req);
            _context.SaveChanges();

            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Username == username && u.PasswordHash == password);
            if (user != null && user.IsActive)
            {
                HttpContext.Session.SetString("UserId", user.Id.ToString());
                HttpContext.Session.SetString("Role", user.Role);
                HttpContext.Session.SetString("Username", user.Username);
                return RedirectToAction("Index", "Song");
            }

            ModelState.AddModelError("", "Неверные данные или аккаунт не активирован");
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        public IActionResult Profile()
        {
            var sid = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(sid)) return RedirectToAction("Login");

            int id = int.Parse(sid);
            var user = _context.Users.FirstOrDefault(u => u.Id == id);
            return View(user);
        }
    }
}

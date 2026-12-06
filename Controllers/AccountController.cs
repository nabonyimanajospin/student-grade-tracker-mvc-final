using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentGradeTrackerMVCFinalExam.Data;
using StudentGradeTrackerMVCFinalExam.Models;

namespace StudentGradeTrackerMVCFinalExam.Controllers
{
    // FR1 - User Access: Login and Registration
    public class AccountController : Controller
    {
        private readonly AppDbContext _db;

        public AccountController(AppDbContext db)
        {
            _db = db;
        }

        // GET: /Account/Login
        public IActionResult Login()
        {
            // Already logged in? Go straight to the dashboard.
            if (HttpContext.Session.GetString("Username") != null)
                return RedirectToAction("Index", "Home");

            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            string username = model.Username.Trim().ToLower();
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Username.ToLower() == username);

            // The stored password is a BCrypt hash, so we verify instead of comparing text
            if (user == null || !BCrypt.Net.BCrypt.Verify(model.Password, user.Password))
            {
                ModelState.AddModelError("", "Invalid username or password. Please try again.");
                return View(model);
            }

            HttpContext.Session.SetString("Username", user.Username);
            TempData["Success"] = $"Welcome back, {user.Username}.";
            return RedirectToAction("Index", "Home");
        }

        // GET: /Account/Register
        public IActionResult Register()
        {
            if (HttpContext.Session.GetString("Username") != null)
                return RedirectToAction("Index", "Home");

            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            string username = model.Username.Trim();

            bool exists = await _db.Users.AnyAsync(u => u.Username.ToLower() == username.ToLower());
            if (exists)
            {
                ModelState.AddModelError("Username", "That username is already taken. Please choose another one.");
                return View(model);
            }

            // Never store the plain password - save a BCrypt hash instead
            var user = new User
            {
                Username = username,
                Password = BCrypt.Net.BCrypt.HashPassword(model.Password)
            };

            try
            {
                _db.Users.Add(user);
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                // Happens if two people register the same username at the same moment
                ModelState.AddModelError("Username", "That username is already taken. Please choose another one.");
                return View(model);
            }

            TempData["Success"] = "Your account has been created. You can now log in.";
            return RedirectToAction("Login");
        }

        // POST: /Account/Logout  (POST + anti-forgery token prevents forced logouts)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["Success"] = "You have been logged out.";
            return RedirectToAction("Login");
        }
    }
}

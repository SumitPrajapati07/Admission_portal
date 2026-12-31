using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Admission_Portal.Data;
using Admission_Portal.Models;
using Admission_Portal.Models.ViewModels;

namespace Admission_Portal.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel());
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == model.Email.ToLower());
            if (user == null || !AppDbContext.VerifyPassword(model.Password, user.PasswordHash))
            {
                ModelState.AddModelError(string.Empty, "Invalid email address or password.");
                return View(model);
            }

            // Set Session Variables
            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserName", user.FullName);
            HttpContext.Session.SetString("UserEmail", user.Email);
            HttpContext.Session.SetString("UserRole", user.Role.ToString());

            TempData["SuccessMessage"] = $"Welcome back, {user.FullName}!";

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            if (user.Role == UserRole.Principal)
            {
                return RedirectToAction("Dashboard", "Principal");
            }

            return RedirectToAction("Dashboard", "Student");
        }

        // GET: /Account/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var emailExists = await _context.Users.AnyAsync(u => u.Email.ToLower() == model.Email.ToLower());
            if (emailExists)
            {
                ModelState.AddModelError("Email", "An account with this email address already exists.");
                return View(model);
            }

            var newUser = new User
            {
                FullName = model.FullName,
                Email = model.Email.Trim(),
                PhoneNumber = model.PhoneNumber,
                PasswordHash = AppDbContext.HashPassword(model.Password),
                Role = UserRole.Student,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            // Auto-login registered student
            HttpContext.Session.SetInt32("UserId", newUser.Id);
            HttpContext.Session.SetString("UserName", newUser.FullName);
            HttpContext.Session.SetString("UserEmail", newUser.Email);
            HttpContext.Session.SetString("UserRole", newUser.Role.ToString());

            TempData["SuccessMessage"] = "Your student account has been created successfully! Welcome to the Admission Portal.";
            return RedirectToAction("Dashboard", "Student");
        }

        // GET: /Account/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["InfoMessage"] = "You have been logged out successfully.";
            return RedirectToAction("Index", "Home");
        }

        // Quick Demo Switcher helper for test convenience
        public async Task<IActionResult> QuickLogin(string role)
        {
            if (role == "principal")
            {
                var principal = await _context.Users.FirstOrDefaultAsync(u => u.Role == UserRole.Principal);
                if (principal != null)
                {
                    HttpContext.Session.SetInt32("UserId", principal.Id);
                    HttpContext.Session.SetString("UserName", principal.FullName);
                    HttpContext.Session.SetString("UserEmail", principal.Email);
                    HttpContext.Session.SetString("UserRole", principal.Role.ToString());
                    TempData["SuccessMessage"] = "Logged in as Principal!";
                    return RedirectToAction("Dashboard", "Principal");
                }
            }
            else if (role == "student")
            {
                var student = await _context.Users.Include(u => u.Applications).FirstOrDefaultAsync(u => u.Role == UserRole.Student && u.Applications.Any())
                              ?? await _context.Users.FirstOrDefaultAsync(u => u.Role == UserRole.Student);
                if (student == null)
                {
                    // Create a sample student
                    student = new User
                    {
                        FullName = "Alexander Wright",
                        Email = "student.demo@mits-university.edu",
                        PhoneNumber = "+1 555-0144",
                        PasswordHash = AppDbContext.HashPassword("Student@123"),
                        Role = UserRole.Student,
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.Users.Add(student);
                    await _context.SaveChangesAsync();
                }

                HttpContext.Session.SetInt32("UserId", student.Id);
                HttpContext.Session.SetString("UserName", student.FullName);
                HttpContext.Session.SetString("UserEmail", student.Email);
                HttpContext.Session.SetString("UserRole", student.Role.ToString());
                TempData["SuccessMessage"] = $"Logged in as Student ({student.FullName})!";
                return RedirectToAction("Dashboard", "Student");
            }

            return RedirectToAction("Login");
        }
    }
}

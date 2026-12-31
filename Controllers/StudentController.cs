using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Admission_Portal.Data;
using Admission_Portal.Models;
using Admission_Portal.Models.ViewModels;
using Admission_Portal.Services;

namespace Admission_Portal.Controllers
{
    public class StudentController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IPdfGeneratorService _pdfService;
        private readonly IWebHostEnvironment _environment;

        public StudentController(AppDbContext context, IPdfGeneratorService pdfService, IWebHostEnvironment environment)
        {
            _context = context;
            _pdfService = pdfService;
            _environment = environment;
        }

        private int? GetCurrentUserId()
        {
            return HttpContext.Session.GetInt32("UserId");
        }

        // GET: /Student/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                TempData["ErrorMessage"] = "Please sign in to access your student portal.";
                return RedirectToAction("Login", "Account");
            }

            var student = await _context.Users.FindAsync(userId.Value);
            if (student == null)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login", "Account");
            }

            var applications = await _context.Applications
                .Where(a => a.UserId == userId.Value)
                .OrderByDescending(a => a.SubmittedAt)
                .ToListAsync();

            ViewBag.Student = student;
            return View(applications);
        }

        // GET: /Student/Apply
        [HttpGet]
        public async Task<IActionResult> Apply()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                TempData["ErrorMessage"] = "Please sign in before filling the admission form.";
                return RedirectToAction("Login", "Account");
            }

            var student = await _context.Users.FindAsync(userId.Value);
            var model = new ApplicationFormViewModel
            {
                FullName = student?.FullName ?? string.Empty,
                Email = student?.Email ?? string.Empty,
                PhoneNumber = student?.PhoneNumber ?? string.Empty
            };

            return View(model);
        }

        // POST: /Student/Apply
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(ApplicationFormViewModel model)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Generate unique Application ID
            var randomNum = new Random().Next(10000, 99999);
            var appNumber = $"ADM-2026-{randomNum}";

            // Handle file uploads
            string uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            string? photoPath = null;
            string? tenthPath = null;
            string? twelfthPath = null;
            string? idProofPath = null;

            if (model.PhotoFile != null && model.PhotoFile.Length > 0)
            {
                var fileName = $"photo_{appNumber}_{Path.GetFileName(model.PhotoFile.FileName)}";
                var filePath = Path.Combine(uploadsFolder, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.PhotoFile.CopyToAsync(stream);
                }
                photoPath = $"/uploads/{fileName}";
            }

            if (model.TenthMarksheetFile != null && model.TenthMarksheetFile.Length > 0)
            {
                var fileName = $"10th_{appNumber}_{Path.GetFileName(model.TenthMarksheetFile.FileName)}";
                var filePath = Path.Combine(uploadsFolder, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.TenthMarksheetFile.CopyToAsync(stream);
                }
                tenthPath = $"/uploads/{fileName}";
            }

            if (model.TwelfthMarksheetFile != null && model.TwelfthMarksheetFile.Length > 0)
            {
                var fileName = $"12th_{appNumber}_{Path.GetFileName(model.TwelfthMarksheetFile.FileName)}";
                var filePath = Path.Combine(uploadsFolder, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.TwelfthMarksheetFile.CopyToAsync(stream);
                }
                twelfthPath = $"/uploads/{fileName}";
            }

            if (model.IdProofFile != null && model.IdProofFile.Length > 0)
            {
                var fileName = $"id_{appNumber}_{Path.GetFileName(model.IdProofFile.FileName)}";
                var filePath = Path.Combine(uploadsFolder, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.IdProofFile.CopyToAsync(stream);
                }
                idProofPath = $"/uploads/{fileName}";
            }

            var application = new AdmissionApplication
            {
                ApplicationNumber = appNumber,
                UserId = userId.Value,
                FullName = model.FullName,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                DateOfBirth = model.DateOfBirth,
                Gender = model.Gender,
                Category = model.Category,
                BloodGroup = model.BloodGroup,
                FatherName = model.FatherName,
                MotherName = model.MotherName,
                Address = model.Address,
                City = model.City,
                State = model.State,
                Pincode = model.Pincode,
                
                TenthBoard = model.TenthBoard,
                TenthSchool = model.TenthSchool,
                TenthYear = model.TenthYear,
                TenthPercentage = model.TenthPercentage,
                TenthRollNo = model.TenthRollNo,

                TwelfthBoard = model.TwelfthBoard,
                TwelfthSchool = model.TwelfthSchool,
                TwelfthYear = model.TwelfthYear,
                TwelfthPercentage = model.TwelfthPercentage,
                TwelfthRollNo = model.TwelfthRollNo,
                TwelfthStream = model.TwelfthStream,

                ProgramType = model.ProgramType,
                CourseName = model.CourseName,
                Specialization = model.Specialization,
                AcademicSession = "2026 - 2027",

                PhotoPath = photoPath,
                TenthMarksheetPath = tenthPath,
                TwelfthMarksheetPath = twelfthPath,
                IdProofPath = idProofPath,

                Status = ApplicationStatus.Submitted,
                SubmittedAt = DateTime.UtcNow
            };

            _context.Applications.Add(application);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Your admission application ({appNumber}) has been submitted successfully! You can track its live progress below.";
            return RedirectToAction("Track", new { id = application.Id });
        }

        // GET: /Student/Track/{id?}
        public async Task<IActionResult> Track(int? id)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                TempData["ErrorMessage"] = "Please sign in to track your application.";
                return RedirectToAction("Login", "Account");
            }

            AdmissionApplication? application = null;
            if (id.HasValue)
            {
                application = await _context.Applications.FirstOrDefaultAsync(a => a.Id == id.Value && a.UserId == userId.Value);
            }
            else
            {
                application = await _context.Applications
                    .Where(a => a.UserId == userId.Value)
                    .OrderByDescending(a => a.SubmittedAt)
                    .FirstOrDefaultAsync();
            }

            if (application == null)
            {
                TempData["InfoMessage"] = "You have not submitted an admission application yet. Please fill out the form first.";
                return RedirectToAction("Apply");
            }

            return View(application);
        }

        // GET: /Student/Details/{id}
        public async Task<IActionResult> Details(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var application = await _context.Applications.FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId.Value);
            if (application == null)
            {
                return NotFound();
            }

            return View(application);
        }

        // GET: /Student/DownloadLetter/{id}
        public async Task<IActionResult> DownloadLetter(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var application = await _context.Applications.FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId.Value);
            if (application == null)
            {
                return NotFound();
            }

            // CRITICAL CHECK: Only allow download if Principal has selected/approved the form
            if (application.Status != ApplicationStatus.Selected)
            {
                TempData["ErrorMessage"] = "Admission letter is available only after the Principal has approved and selected your application.";
                return RedirectToAction("Track", new { id = application.Id });
            }

            var pdfBytes = _pdfService.GenerateAdmissionLetterPdf(application);
            var fileName = $"Admission_Offer_Letter_{application.ApplicationNumber}.pdf";

            return File(pdfBytes, "application/pdf", fileName);
        }

        // GET: /Student/DownloadSummary/{id}
        public async Task<IActionResult> DownloadSummary(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var application = await _context.Applications.FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId.Value);
            if (application == null)
            {
                return NotFound();
            }

            var pdfBytes = _pdfService.GenerateApplicationSummaryPdf(application);
            var fileName = $"Admission_Application_{application.ApplicationNumber}.pdf";

            return File(pdfBytes, "application/pdf", fileName);
        }
    }
}

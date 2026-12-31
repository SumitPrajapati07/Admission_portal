using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Admission_Portal.Data;
using Admission_Portal.Models;
using Admission_Portal.Models.ViewModels;
using Admission_Portal.Services;

namespace Admission_Portal.Controllers
{
    [Route("principal")]
    [Route("principel")]
    public class PrincipalController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IPdfGeneratorService _pdfService;

        public PrincipalController(AppDbContext context, IPdfGeneratorService pdfService)
        {
            _context = context;
            _pdfService = pdfService;
        }

        private bool IsPrincipal()
        {
            var role = HttpContext.Session.GetString("UserRole");
            return role == UserRole.Principal.ToString();
        }

        // GET: /principal or /principel
        [HttpGet("")]
        [HttpGet("index")]
        public IActionResult Index()
        {
            if (IsPrincipal())
            {
                return RedirectToAction(nameof(Dashboard));
            }

            return View("AccessGate");
        }

        // POST: /principal/verifygate or /principel/verifygate
        [HttpPost("verifygate")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyGate(string password)
        {
            var cleanPwd = (password ?? "").Trim();
            if (string.Equals(cleanPwd, "principel@1234", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(cleanPwd, "principal@1234", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(cleanPwd, "principal@123", StringComparison.OrdinalIgnoreCase))
            {
                var principal = await _context.Users.FirstOrDefaultAsync(u => u.Role == UserRole.Principal);
                if (principal == null)
                {
                    principal = new User
                    {
                        FullName = "Dr. Arthur Vance (Principal)",
                        Email = "principal@lokmanyacollege.edu",
                        PasswordHash = AppDbContext.HashPassword("principel@1234"),
                        Role = UserRole.Principal,
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.Users.Add(principal);
                    await _context.SaveChangesAsync();
                }

                HttpContext.Session.SetInt32("UserId", principal.Id);
                HttpContext.Session.SetString("UserName", principal.FullName);
                HttpContext.Session.SetString("UserEmail", principal.Email);
                HttpContext.Session.SetString("UserRole", principal.Role.ToString());

                TempData["SuccessMessage"] = "Principal authentication verified successfully! Welcome to the Principal Dashboard.";
                return RedirectToAction(nameof(Dashboard));
            }

            ViewBag.ErrorMessage = "Invalid Principal password. Please enter 'principel@1234'.";
            return View("AccessGate");
        }

        // GET: /principal/dashboard
        [HttpGet("dashboard")]
        public async Task<IActionResult> Dashboard(string? statusFilter, string? search)
        {
            if (!IsPrincipal())
            {
                TempData["InfoMessage"] = "Please enter the Principal password to access this dashboard.";
                return RedirectToAction(nameof(Index));
            }

            ViewData["HideNavbar"] = true;

            var query = _context.Applications.Include(a => a.User).AsQueryable();

            if (!string.IsNullOrEmpty(statusFilter) && Enum.TryParse<ApplicationStatus>(statusFilter, out var status))
            {
                query = query.Where(a => a.Status == status);
            }

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(a => a.FullName.Contains(search) || 
                                         a.ApplicationNumber.Contains(search) || 
                                         a.CourseName.Contains(search) ||
                                         a.Email.Contains(search));
            }

            var applications = await query.OrderByDescending(a => a.SubmittedAt).ToListAsync();

            // Fetch dedicated Principal Decisions from database
            var decisions = await _context.PrincipalDecisions
                .OrderByDescending(d => d.DecidedAt)
                .ToListAsync();

            ViewBag.PrincipalDecisions = decisions;
            ViewBag.TotalCount = await _context.Applications.CountAsync();
            ViewBag.SubmittedCount = await _context.Applications.CountAsync(a => a.Status == ApplicationStatus.Submitted);
            ViewBag.UnderReviewCount = await _context.Applications.CountAsync(a => a.Status == ApplicationStatus.UnderReview);
            ViewBag.SelectedCount = await _context.Applications.CountAsync(a => a.Status == ApplicationStatus.Selected);
            ViewBag.RejectedCount = await _context.Applications.CountAsync(a => a.Status == ApplicationStatus.Rejected);
            ViewBag.CurrentStatus = statusFilter;
            ViewBag.CurrentSearch = search;

            return View(applications);
        }

        // GET: /principal/review/{id}
        [HttpGet("review/{id}")]
        public async Task<IActionResult> Review(int id)
        {
            if (!IsPrincipal())
            {
                return RedirectToAction(nameof(Index));
            }

            ViewData["HideNavbar"] = true;

            var app = await _context.Applications.Include(a => a.User).FirstOrDefaultAsync(a => a.Id == id);
            if (app == null)
            {
                return NotFound();
            }

            var model = new PrincipalActionViewModel
            {
                ApplicationId = app.Id,
                ApplicationNumber = app.ApplicationNumber,
                StudentName = app.FullName,
                CourseName = app.CourseName,
                Decision = app.Status,
                Remarks = app.PrincipalRemarks ?? "Selected based on high academic merit and credentials verification.",
                MeritRank = app.MeritRank ?? $"Rank #{100 + app.Id}",
                AdmissionFee = app.AdmissionFee ?? 2450.00m,
                ReportingDate = app.ReportingDate ?? DateTime.UtcNow.AddDays(14)
            };

            ViewBag.Application = app;
            return View(model);
        }

        // POST: /principal/review or /principal/review/{id}
        [HttpPost("review")]
        [HttpPost("review/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Review(PrincipalActionViewModel model, int? id)
        {
            if (!IsPrincipal())
            {
                return RedirectToAction(nameof(Index));
            }

            var targetId = model.ApplicationId > 0 ? model.ApplicationId : (id ?? 0);
            var app = await _context.Applications.FindAsync(targetId);
            if (app == null)
            {
                return NotFound();
            }

            var principalName = HttpContext.Session.GetString("UserName") ?? "Dr. Arthur Vance (Principal)";

            app.Status = model.Decision;
            app.PrincipalRemarks = model.Remarks;
            app.MeritRank = model.MeritRank;
            app.AdmissionFee = model.AdmissionFee;
            app.ReportingDate = model.ReportingDate;
            app.ReviewedAt = DateTime.UtcNow;
            app.ReviewedBy = principalName;

            await _context.SaveChangesAsync();

            // Record to dedicated PrincipalDecisions table
            await RecordPrincipalDecisionAsync(app, principalName);

            if (model.Decision == ApplicationStatus.Selected)
            {
                TempData["SuccessMessage"] = $"Application {app.ApplicationNumber} for {app.FullName} has been APPROVED / SELECTED! Saved to Principal Decisions table.";
            }
            else if (model.Decision == ApplicationStatus.Rejected)
            {
                TempData["InfoMessage"] = $"Application {app.ApplicationNumber} for {app.FullName} has been REJECTED. Saved to Principal Decisions table.";
            }
            else
            {
                TempData["InfoMessage"] = $"Application {app.ApplicationNumber} status updated to {model.Decision}.";
            }

            return RedirectToAction(nameof(Dashboard));
        }

        // POST: /principal/quickapprove/{id}
        [HttpPost("quickapprove/{id}")]
        public async Task<IActionResult> QuickApprove(int id)
        {
            if (!IsPrincipal())
            {
                return RedirectToAction(nameof(Index));
            }

            var principalName = HttpContext.Session.GetString("UserName") ?? "Dr. Arthur Vance (Principal)";
            var app = await _context.Applications.FindAsync(id);
            if (app != null)
            {
                app.Status = ApplicationStatus.Selected;
                app.PrincipalRemarks = "Selected on Merit in First Admission List. Congratulations!";
                app.MeritRank = $"AIR-{100 + app.Id}";
                app.AdmissionFee = 2450.00m;
                app.ReportingDate = DateTime.UtcNow.AddDays(14);
                app.ReviewedAt = DateTime.UtcNow;
                app.ReviewedBy = principalName;

                await _context.SaveChangesAsync();

                // Record to dedicated PrincipalDecisions table
                await RecordPrincipalDecisionAsync(app, principalName);

                TempData["SuccessMessage"] = $"Selected {app.FullName} ({app.ApplicationNumber})! Recorded in Principal Decisions table.";
            }

            return RedirectToAction(nameof(Dashboard));
        }

        private async Task RecordPrincipalDecisionAsync(AdmissionApplication app, string decidedBy)
        {
            var existingDecision = await _context.PrincipalDecisions.FirstOrDefaultAsync(d => d.ApplicationId == app.Id);
            if (existingDecision == null)
            {
                existingDecision = new PrincipalDecision
                {
                    ApplicationId = app.Id,
                    ApplicationNumber = app.ApplicationNumber,
                    StudentName = app.FullName,
                    StudentEmail = app.Email,
                    StudentPhone = app.PhoneNumber,
                    CourseName = app.CourseName,
                    Specialization = app.Specialization,
                    TwelfthPercentage = app.TwelfthPercentage,
                    TenthPercentage = app.TenthPercentage,
                    Decision = app.Status,
                    PrincipalRemarks = app.PrincipalRemarks,
                    MeritRank = app.MeritRank,
                    AdmissionFee = app.AdmissionFee,
                    ReportingDate = app.ReportingDate,
                    DecidedAt = app.ReviewedAt ?? DateTime.UtcNow,
                    DecidedBy = decidedBy
                };
                _context.PrincipalDecisions.Add(existingDecision);
            }
            else
            {
                existingDecision.Decision = app.Status;
                existingDecision.PrincipalRemarks = app.PrincipalRemarks;
                existingDecision.MeritRank = app.MeritRank;
                existingDecision.AdmissionFee = app.AdmissionFee;
                existingDecision.ReportingDate = app.ReportingDate;
                existingDecision.DecidedAt = DateTime.UtcNow;
                existingDecision.DecidedBy = decidedBy;
            }

            await _context.SaveChangesAsync();
        }

        // GET: /principal/downloadletter/{id}
        [HttpGet("downloadletter/{id}")]
        public async Task<IActionResult> DownloadLetter(int id)
        {
            if (!IsPrincipal())
            {
                return RedirectToAction(nameof(Index));
            }

            var application = await _context.Applications.FindAsync(id);
            if (application == null)
            {
                return NotFound();
            }

            var pdfBytes = _pdfService.GenerateAdmissionLetterPdf(application);
            return File(pdfBytes, "application/pdf", $"Admission_Letter_{application.ApplicationNumber}.pdf");
        }

        // GET: /principal/downloadreport
        [HttpGet("downloadreport")]
        public async Task<IActionResult> DownloadReport(string? statusFilter, string? search)
        {
            if (!IsPrincipal())
            {
                return RedirectToAction(nameof(Index));
            }

            var query = _context.Applications.Include(a => a.User).AsQueryable();

            var filterLabel = "All Registered Applicants";
            if (!string.IsNullOrEmpty(statusFilter) && Enum.TryParse<ApplicationStatus>(statusFilter, out var status))
            {
                query = query.Where(a => a.Status == status);
                filterLabel = status switch
                {
                    ApplicationStatus.Selected => "Approved / Selected Students (Official Merit List)",
                    ApplicationStatus.Rejected => "Rejected / Ineligible Applications",
                    ApplicationStatus.UnderReview => "Applications Under Active Scrutiny",
                    ApplicationStatus.Submitted => "Fresh Submissions Awaiting Review",
                    _ => status.ToString()
                };
            }

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(a => a.FullName.Contains(search) || 
                                         a.ApplicationNumber.Contains(search) || 
                                         a.CourseName.Contains(search) ||
                                         a.Email.Contains(search));
                filterLabel += $" (Search: \"{search}\")";
            }

            var applications = await query.OrderByDescending(a => a.SubmittedAt).ToListAsync();
            var principalName = HttpContext.Session.GetString("UserName") ?? "Dr. Arthur Vance (Principal)";

            var reportTitle = "Official Student Admissions & Scrutiny Master Report (2026-2027)";
            var pdfBytes = _pdfService.GenerateCollegeApplicantsReportPdf(applications, reportTitle, filterLabel, principalName);

            var filename = $"Lokmanya_College_Admissions_Report_{DateTime.UtcNow:yyyyMMdd_HHmm}.pdf";
            if (statusFilter == "Selected") filename = $"Lokmanya_College_Selected_Merit_List_{DateTime.UtcNow:yyyyMMdd}.pdf";
            if (statusFilter == "Rejected") filename = $"Lokmanya_College_Rejected_Applicants_{DateTime.UtcNow:yyyyMMdd}.pdf";

            return File(pdfBytes, "application/pdf", filename);
        }
    }
}

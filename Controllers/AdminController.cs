using BGVApp.Data;
using BGVApp.Models;
using BGVApp.Services;
using BGVApp.ViewModels;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BGVApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IUserService _userService;
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(IUserService userService, ApplicationDbContext db,
            IWebHostEnvironment env, UserManager<ApplicationUser> userManager)
        {
            _userService = userService;
            _db = db;
            _env = env;
            _userManager = userManager;
        }

        public async Task<IActionResult> Dashboard()
        {
            // Get candidates WITH their submissions eagerly loaded
            var candidateRole = await _db.Roles.FirstOrDefaultAsync(r => r.Name == "Candidate");
            List<ApplicationUser> candidates = new();

            if (candidateRole != null)
            {
                var userIds = await _db.UserRoles
                    .Where(ur => ur.RoleId == candidateRole.Id)
                    .Select(ur => ur.UserId)
                    .ToListAsync();

                candidates = await _db.Users
                    .Include(u => u.BGVSubmission)
                    .Where(u => userIds.Contains(u.Id))
                    .OrderByDescending(u => u.CreatedAt)
                    .ToListAsync();
            }

            var vm = new CandidateListViewModel
            {
                Candidates = candidates,
                TotalCount = candidates.Count,
                ActiveCount = candidates.Count(c => c.IsActive),
                SubmittedCount = candidates.Count(c =>
                    c.BGVSubmission != null &&
                    (c.BGVSubmission.Status == SubmissionStatus.Submitted ||
                     c.BGVSubmission.Status == SubmissionStatus.Approved))
            };
            return View(vm);
        }

        public async Task<IActionResult> ViewSubmission(string id)
        {
            var user = await _db.Users
                .Include(u => u.BGVSubmission)
                .FirstOrDefaultAsync(u => u.Id == id);
            if (user == null) return NotFound();
            return View(new AdminSubmissionViewModel { User = user, Submission = user.BGVSubmission });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int submissionId, SubmissionStatus status, string remarks)
        {
            var sub = await _db.BGVSubmissions.FindAsync(submissionId);
            if (sub != null)
            {
                sub.Status = status;
                sub.AdminRemarks = remarks;
                sub.UpdatedAt = DateTime.UtcNow;
                await _db.SaveChangesAsync();
                TempData["Success"] = "Status updated successfully.";
                return RedirectToAction("ViewSubmission", new { id = sub.UserId });
            }
            return RedirectToAction("Dashboard");
        }

        [HttpGet]
        public IActionResult CreateCandidate() => View(new CreateCandidateViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCandidate(CreateCandidateViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var result = await _userService.CreateCandidateAsync(model);
            if (result.Succeeded)
            {
                TempData["Success"] = $"Candidate '{model.FullName}' created successfully.";
                return RedirectToAction("Dashboard");
            }
            foreach (var e in result.Errors) ModelState.AddModelError("", e.Description);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> EditCandidate(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();
            return View(new EditCandidateViewModel
            {
                Id = user.Id, FullName = user.FullName, Email = user.Email ?? "",
                EmployeeId = user.EmployeeId, Department = user.Department,
                Designation = user.Designation, PhoneNumber = user.PhoneNumber,
                IsActive = user.IsActive
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCandidate(EditCandidateViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var result = await _userService.UpdateCandidateAsync(model);
            if (result.Succeeded)
            {
                TempData["Success"] = "Candidate updated successfully.";
                return RedirectToAction("Dashboard");
            }
            foreach (var e in result.Errors) ModelState.AddModelError("", e.Description);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(string id)
        {
            var isActive = await _userService.ToggleActiveStatusAsync(id);
            TempData["Success"] = isActive ? "Candidate activated." : "Candidate deactivated.";
            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCandidate(string id)
        {
            await _userService.DeleteCandidateAsync(id);
            TempData["Success"] = "Candidate deleted successfully.";
            return RedirectToAction("Dashboard");
        }

        public async Task<IActionResult> DownloadExcel()
        {
            var candidateRole = await _db.Roles.FirstOrDefaultAsync(r => r.Name == "Candidate");
            List<ApplicationUser> candidates = new();
            if (candidateRole != null)
            {
                var userIds = await _db.UserRoles
                    .Where(ur => ur.RoleId == candidateRole.Id)
                    .Select(ur => ur.UserId).ToListAsync();
                candidates = await _db.Users
                    .Include(u => u.BGVSubmission)
                    .Where(u => userIds.Contains(u.Id))
                    .OrderByDescending(u => u.CreatedAt)
                    .ToListAsync();
            }

            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("BGV Data");

            var headers = new[] {"Full Name", "Email", "Phone","BGV Status", "Account Active", "Created On","Submitted At", "Bank Name", "Account Number", "IFSC Code", "Branch", "Admin Remarks" };

            for (int i = 0; i < headers.Length; i++)
            {
                var cell = ws.Cell(1, i + 1);
                cell.Value = headers[i];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#1a3c6e");
                cell.Style.Font.FontColor = XLColor.White;
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            }

            int row = 2;
            foreach (var c in candidates)
            {
                var s = c.BGVSubmission;
                //ws.Cell(row, 1).Value = c.EmployeeId ?? "-";
                ws.Cell(row, 2).Value = c.FullName;
                ws.Cell(row, 3).Value = c.Email;
                ws.Cell(row, 4).Value = c.PhoneNumber ?? "-";
                //ws.Cell(row, 5).Value = c.Department ?? "-";
                //ws.Cell(row, 6).Value = c.Designation ?? "-";
                ws.Cell(row, 7).Value = s?.Status.ToString() ?? "No Submission";
                ws.Cell(row, 8).Value = c.IsActive ? "Active" : "Inactive";
                ws.Cell(row, 9).Value = c.CreatedAt.ToString("dd-MMM-yyyy");
                ws.Cell(row, 10).Value = s?.SubmittedAt?.ToString("dd-MMM-yyyy HH:mm") ?? "-";
                ws.Cell(row, 11).Value = s?.BankName ?? "-";
                ws.Cell(row, 12).Value = s?.BankAccountNumber ?? "-";
                ws.Cell(row, 13).Value = s?.IfscCode ?? "-";
                ws.Cell(row, 14).Value = s?.BranchName ?? "-";
                ws.Cell(row, 15).Value = s?.AdminRemarks ?? "-";
                // Alternate row color
                if (row % 2 == 0)
                    for (int col = 1; col <= headers.Length; col++)
                        ws.Cell(row, col).Style.Fill.BackgroundColor = XLColor.FromHtml("#f8fafc");
                row++;
            }
            ws.Columns().AdjustToContents();

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            return File(ms.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"BGV_Data_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
        }

        public async Task<IActionResult> DownloadFile(string path)
        {
            if (string.IsNullOrEmpty(path)) return NotFound();
            var full = Path.Combine(_env.WebRootPath, path.TrimStart('/'));
            if (!System.IO.File.Exists(full)) return NotFound();
            var bytes = await System.IO.File.ReadAllBytesAsync(full);
            return File(bytes, "application/octet-stream", Path.GetFileName(full));
        }
    }
}

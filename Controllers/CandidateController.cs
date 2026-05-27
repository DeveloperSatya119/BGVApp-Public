using Microsoft.AspNetCore.Authentication;
using BGVApp.Data;
using BGVApp.Models;
using BGVApp.Services;
using BGVApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BGVApp.Controllers
{
    [Authorize(Roles = "Candidate")]
    public class CandidateController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IFileService _fileService;
        private readonly ApplicationDbContext _db;
        private readonly IUserService _userService;

        public CandidateController(UserManager<ApplicationUser> userManager, IFileService fileService,
            ApplicationDbContext db, IUserService userService)
        {
            _userManager = userManager;
            _fileService = fileService;
            _db = db;
            _userService = userService;
        }

        public async Task<IActionResult> Form()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();
            if (!user.IsActive) { await HttpContext.SignOutAsync(); return RedirectToAction("Login", "Account"); }

            var sub = await _userService.GetOrCreateSubmissionAsync(user.Id);
            var vm = MapToViewModel(sub);
            return View(vm);
        }

        [HttpPost]
        [RequestSizeLimit(104857600)]
        public async Task<IActionResult> SaveForm(BGVFormViewModel model, string action)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var sub = await _db.BGVSubmissions.FirstOrDefaultAsync(s => s.UserId == user.Id)
                      ?? new BGVSubmission { UserId = user.Id };

            // Save files
            sub.PanCardPath = await SaveOrKeep(model.PanCard, sub.PanCardPath, "id");
            sub.AadharCardPath = await SaveOrKeep(model.AadharCard, sub.AadharCardPath, "id");
            sub.DrivingLicensePath = await SaveOrKeep(model.DrivingLicense, sub.DrivingLicensePath, "id");
            sub.PassportPath = await SaveOrKeep(model.Passport, sub.PassportPath, "id");
            sub.VoterIdPath = await SaveOrKeep(model.VoterId, sub.VoterIdPath, "id");

            sub.RelievingJoiningLetterPath = await SaveOrKeep(model.RelievingJoiningLetter, sub.RelievingJoiningLetterPath, "employment");
            sub.PayslipPath = await SaveOrKeep(model.Payslip, sub.PayslipPath, "employment");
            sub.BankStatementPath = await SaveOrKeep(model.BankStatement, sub.BankStatementPath, "employment");
            sub.Form26APath = await SaveOrKeep(model.Form26A, sub.Form26APath, "employment");
            sub.Form16Path = await SaveOrKeep(model.Form16, sub.Form16Path, "employment");
            sub.ServicePassbookPath = await SaveOrKeep(model.ServicePassbook, sub.ServicePassbookPath, "employment");

            sub.BankAccountNumber = model.BankAccountNumber;
            sub.BankName = model.BankName;
            sub.IfscCode = model.IfscCode;
            sub.BranchName = model.BranchName;
            sub.CancelledChequePath = await SaveOrKeep(model.CancelledCheque, sub.CancelledChequePath, "personal");

            sub.TenthMarksheetPath = await SaveOrKeep(model.TenthMarksheet, sub.TenthMarksheetPath, "education");
            sub.TwelfthMarksheetPath = await SaveOrKeep(model.TwelfthMarksheet, sub.TwelfthMarksheetPath, "education");
            sub.BtechMarksheetPath = await SaveOrKeep(model.BtechMarksheet, sub.BtechMarksheetPath, "education");
            sub.PGMarksheetPath = await SaveOrKeep(model.PGMarksheet, sub.PGMarksheetPath, "education");

            sub.BgvFormPath = await SaveOrKeep(model.BgvForm, sub.BgvFormPath, "templates");
            sub.BgvConsentFormPath = await SaveOrKeep(model.BgvConsentForm, sub.BgvConsentFormPath, "templates");

            sub.UpdatedAt = DateTime.UtcNow;

            if (action == "submit")
            {
                sub.Status = SubmissionStatus.Submitted;
                sub.SubmittedAt = DateTime.UtcNow;
                TempData["Success"] = "Your BGV form has been submitted successfully!";
            }
            else
            {
                TempData["Success"] = "Progress saved successfully.";
            }

            if (sub.Id == 0) _db.BGVSubmissions.Add(sub);
            else _db.BGVSubmissions.Update(sub);
            await _db.SaveChangesAsync();

            return RedirectToAction("Form");
        }

        private async Task<string?> SaveOrKeep(IFormFile? file, string? existing, string folder)
        {
            if (file != null && file.Length > 0)
                return await _fileService.SaveFileAsync(file, folder);
            return existing;
        }

        private BGVFormViewModel MapToViewModel(BGVSubmission sub)
        {
            return new BGVFormViewModel
            {
                SubmissionId = sub.Id, UserId = sub.UserId, Status = sub.Status,
                PanCardPath = sub.PanCardPath, AadharCardPath = sub.AadharCardPath,
                DrivingLicensePath = sub.DrivingLicensePath, PassportPath = sub.PassportPath,
                VoterIdPath = sub.VoterIdPath,
                RelievingJoiningLetterPath = sub.RelievingJoiningLetterPath,
                PayslipPath = sub.PayslipPath, BankStatementPath = sub.BankStatementPath,
                Form26APath = sub.Form26APath, Form16Path = sub.Form16Path,
                ServicePassbookPath = sub.ServicePassbookPath,
                BankAccountNumber = sub.BankAccountNumber, BankName = sub.BankName,
                IfscCode = sub.IfscCode, BranchName = sub.BranchName,
                CancelledChequePath = sub.CancelledChequePath,
                TenthMarksheetPath = sub.TenthMarksheetPath, TwelfthMarksheetPath = sub.TwelfthMarksheetPath,
                BtechMarksheetPath = sub.BtechMarksheetPath, PGMarksheetPath = sub.PGMarksheetPath,
                BgvFormPath = sub.BgvFormPath, BgvConsentFormPath = sub.BgvConsentFormPath
            };
        }
    }
}

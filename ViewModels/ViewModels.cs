using System.ComponentModel.DataAnnotations;
using BGVApp.Models;

namespace BGVApp.ViewModels
{
    public class CreateCandidateViewModel
    {
        [Required, StringLength(100)]
        public string FullName { get; set; } = string.Empty;
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required, MinLength(6)]
        public string Password { get; set; } = string.Empty;
        public string? EmployeeId { get; set; }
        public string? Department { get; set; }
        public string? Designation { get; set; }
        public string? PhoneNumber { get; set; }
    }

    public class EditCandidateViewModel
    {
        public string Id { get; set; } = string.Empty;
        [Required, StringLength(100)]
        public string FullName { get; set; } = string.Empty;
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
        public string? EmployeeId { get; set; }
        public string? Department { get; set; }
        public string? Designation { get; set; }
        public string? PhoneNumber { get; set; }
        public bool IsActive { get; set; }
        public string? NewPassword { get; set; }
    }

    public class CandidateListViewModel
    {
        public List<ApplicationUser> Candidates { get; set; } = new();
        public int TotalCount { get; set; }
        public int ActiveCount { get; set; }
        public int SubmittedCount { get; set; }
    }

    public class BGVFormViewModel
    {
        public int SubmissionId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public SubmissionStatus Status { get; set; }

        // ID Section
        public IFormFile? PanCard { get; set; }
        public string? PanCardPath { get; set; }
        public IFormFile? AadharCard { get; set; }
        public string? AadharCardPath { get; set; }
        public IFormFile? DrivingLicense { get; set; }
        public string? DrivingLicensePath { get; set; }
        public IFormFile? Passport { get; set; }
        public string? PassportPath { get; set; }
        public IFormFile? VoterId { get; set; }
        public string? VoterIdPath { get; set; }

        // Employment
        public IFormFile? RelievingJoiningLetter { get; set; }
        public string? RelievingJoiningLetterPath { get; set; }
        public IFormFile? Payslip { get; set; }
        public string? PayslipPath { get; set; }
        public IFormFile? BankStatement { get; set; }
        public string? BankStatementPath { get; set; }
        public IFormFile? Form26A { get; set; }
        public string? Form26APath { get; set; }
        public IFormFile? Form16 { get; set; }
        public string? Form16Path { get; set; }
        public IFormFile? ServicePassbook { get; set; }
        public string? ServicePassbookPath { get; set; }

        // Personal
        public string? BankAccountNumber { get; set; }
        public string? BankName { get; set; }
        public string? IfscCode { get; set; }
        public string? BranchName { get; set; }
        public IFormFile? CancelledCheque { get; set; }
        public string? CancelledChequePath { get; set; }

        // Education
        public IFormFile? TenthMarksheet { get; set; }
        public string? TenthMarksheetPath { get; set; }
        public IFormFile? TwelfthMarksheet { get; set; }
        public string? TwelfthMarksheetPath { get; set; }
        public IFormFile? BtechMarksheet { get; set; }
        public string? BtechMarksheetPath { get; set; }
        public IFormFile? PGMarksheet { get; set; }
        public string? PGMarksheetPath { get; set; }

        // Templates
        public IFormFile? BgvForm { get; set; }
        public string? BgvFormPath { get; set; }
        public IFormFile? BgvConsentForm { get; set; }
        public string? BgvConsentFormPath { get; set; }
    }

    public class AdminSubmissionViewModel
    {
        public ApplicationUser User { get; set; } = null!;
        public BGVSubmission? Submission { get; set; }
    }
}

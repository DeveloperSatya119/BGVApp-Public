using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace BGVApp.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [StringLength(20)]
        public string? EmployeeId { get; set; }

        [StringLength(100)]
        public string? Department { get; set; }

        [StringLength(100)]
        public string? Designation { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public BGVSubmission? BGVSubmission { get; set; }
    }

    public class BGVSubmission
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        public SubmissionStatus Status { get; set; } = SubmissionStatus.InProgress;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? SubmittedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // ID Section
        public string? PanCardPath { get; set; }
        public string? AadharCardPath { get; set; }
        public string? DrivingLicensePath { get; set; }
        public string? PassportPath { get; set; }
        public string? VoterIdPath { get; set; }

        // Employment History
        public string? RelievingJoiningLetterPath { get; set; }
        public string? PayslipPath { get; set; }
        public string? BankStatementPath { get; set; }
        public string? Form26APath { get; set; }
        public string? Form16Path { get; set; }
        public string? ServicePassbookPath { get; set; }

        // Personal Details
        public string? BankAccountNumber { get; set; }
        public string? BankName { get; set; }
        public string? IfscCode { get; set; }
        public string? BranchName { get; set; }
        public string? CancelledChequePath { get; set; }

        // Educational Documents
        public string? TenthMarksheetPath { get; set; }
        public string? TwelfthMarksheetPath { get; set; }
        public string? BtechMarksheetPath { get; set; }
        public string? PGMarksheetPath { get; set; }

        // Templates
        public string? BgvFormPath { get; set; }
        public string? BgvConsentFormPath { get; set; }

        // Admin Notes
        public string? AdminRemarks { get; set; }
    }

    public enum SubmissionStatus
    {
        InProgress = 0,
        Submitted = 1,
        UnderReview = 2,
        Approved = 3,
        Rejected = 4
    }
}

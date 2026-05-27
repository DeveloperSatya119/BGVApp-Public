using BGVApp.Data;
using BGVApp.Models;
using BGVApp.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BGVApp.Services
{
    public interface IUserService
    {
        Task<List<ApplicationUser>> GetAllCandidatesAsync();
        Task<ApplicationUser?> GetUserWithSubmissionAsync(string userId);
        Task<IdentityResult> CreateCandidateAsync(CreateCandidateViewModel model);
        Task<IdentityResult> UpdateCandidateAsync(EditCandidateViewModel model);
        Task<bool> ToggleActiveStatusAsync(string userId);
        Task<bool> DeleteCandidateAsync(string userId);
        Task<BGVSubmission> GetOrCreateSubmissionAsync(string userId);
    }

    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _db;

        public UserService(UserManager<ApplicationUser> userManager, ApplicationDbContext db)
        {
            _userManager = userManager;
            _db = db;
        }

        public async Task<List<ApplicationUser>> GetAllCandidatesAsync()
        {
            // Get candidate role users with submissions included
            var candidateRole = await _db.Roles.FirstOrDefaultAsync(r => r.Name == "Candidate");
            if (candidateRole == null) return new List<ApplicationUser>();

            var userIds = await _db.UserRoles
                .Where(ur => ur.RoleId == candidateRole.Id)
                .Select(ur => ur.UserId)
                .ToListAsync();

            return await _db.Users
                .Include(u => u.BGVSubmission)
                .Where(u => userIds.Contains(u.Id))
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();
        }

        public async Task<ApplicationUser?> GetUserWithSubmissionAsync(string userId)
        {
            return await _db.Users
                .Include(u => u.BGVSubmission)
                .FirstOrDefaultAsync(u => u.Id == userId);
        }

        public async Task<IdentityResult> CreateCandidateAsync(CreateCandidateViewModel model)
        {
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = model.FullName,
                //EmployeeId = model.EmployeeId,
                //Department = model.Department,
                //Designation = model.Designation,
                IsActive = true,
                EmailConfirmed = true,
                PhoneNumber = model.PhoneNumber,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "Candidate");
                _db.BGVSubmissions.Add(new BGVSubmission
                {
                    UserId = user.Id,
                    Status = SubmissionStatus.InProgress,
                    CreatedAt = DateTime.UtcNow
                });
                await _db.SaveChangesAsync();
            }
            return result;
        }

        public async Task<IdentityResult> UpdateCandidateAsync(EditCandidateViewModel model)
        {
            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null)
                return IdentityResult.Failed(new IdentityError { Description = "User not found." });

            user.FullName = model.FullName;
            //user.EmployeeId = model.EmployeeId;
            //user.Department = model.Department;
            //user.Designation = model.Designation;
            user.PhoneNumber = model.PhoneNumber;
            user.IsActive = model.IsActive;
            user.UpdatedAt = DateTime.UtcNow;

            if (!string.IsNullOrWhiteSpace(model.NewPassword))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var pwResult = await _userManager.ResetPasswordAsync(user, token, model.NewPassword);
                if (!pwResult.Succeeded) return pwResult;
            }

            return await _userManager.UpdateAsync(user);
        }

        public async Task<bool> ToggleActiveStatusAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return false;
            user.IsActive = !user.IsActive;
            user.UpdatedAt = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);
            return user.IsActive;
        }

        public async Task<bool> DeleteCandidateAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return false;
            var sub = await _db.BGVSubmissions.FirstOrDefaultAsync(s => s.UserId == userId);
            if (sub != null) _db.BGVSubmissions.Remove(sub);
            await _db.SaveChangesAsync();
            await _userManager.DeleteAsync(user);
            return true;
        }

        public async Task<BGVSubmission> GetOrCreateSubmissionAsync(string userId)
        {
            var sub = await _db.BGVSubmissions.FirstOrDefaultAsync(s => s.UserId == userId);
            if (sub == null)
            {
                sub = new BGVSubmission
                {
                    UserId = userId,
                    Status = SubmissionStatus.InProgress,
                    CreatedAt = DateTime.UtcNow
                };
                _db.BGVSubmissions.Add(sub);
                await _db.SaveChangesAsync();
            }
            return sub;
        }
    }
}

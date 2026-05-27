using BGVApp.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BGVApp.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<BGVSubmission> BGVSubmissions { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<BGVSubmission>()
                .HasOne(s => s.User)
                .WithOne(u => u.BGVSubmission)
                .HasForeignKey<BGVSubmission>(s => s.UserId);
        }
    }
}
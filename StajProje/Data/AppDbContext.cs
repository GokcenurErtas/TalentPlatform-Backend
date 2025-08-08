using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StajProje.Models;

namespace StajProje.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser, IdentityRole<int>, int>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Company> Companies { get; set; } = null!;
        public DbSet<JobAdd> JobAds { get; set; } = null!;
        public DbSet<JobApplication> JobApplications { get; set; } = null!;
        public DbSet<JobAdFormField> JobAdFormFields { get; set; } = null!;
        public DbSet<JobApplicationAnswer> JobApplicationAnswers { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Company>()
        .HasMany(c => c.Users)
        .WithOne(u => u.Company)
        .HasForeignKey(u => u.CompanyId)
        .OnDelete(DeleteBehavior.Restrict);

            
            builder.Entity<JobAdFormField>()
                .HasOne(f => f.JobAd)
                .WithMany(j => j.FormFields)
                .HasForeignKey(f => f.JobAdId)
                .OnDelete(DeleteBehavior.Cascade);  

            
            builder.Entity<JobApplicationAnswer>()
                .HasOne(ans => ans.Application)
                .WithMany(app => app.Answers)
                .HasForeignKey(ans => ans.ApplicationId)
                .OnDelete(DeleteBehavior.Restrict);  

            
            builder.Entity<JobApplicationAnswer>()
                .HasOne(ans => ans.Field)
                .WithMany(f => f.Answers)
                .HasForeignKey(ans => ans.FieldId)
                .OnDelete(DeleteBehavior.Restrict); 

        }
    }
}

using EnglishCourse.Entity;
using EnglishCourse.Identity.Configuration;
using EnglishCourse.Identity.Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EnglishCourse.Identity
{
    public class IdentityContext : IdentityDbContext
    {
        public DbSet<UserBonus> UserBonus { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<TrialLesson> TrialLessons { get; set; }
        public IdentityContext(DbContextOptions options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfiguration(new RoleGonfiguration());
        }
    }
}

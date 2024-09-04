using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace WorkManagement.Models
{
    public class ApplicationDbContext : IdentityDbContext<User,IdentityRole,string>
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        #region DbSets

        public virtual DbSet<Models.Task> Tasks { get; set; }
        public virtual DbSet<Models.Reminder> Reminders { get; set; }

        #endregion
    }
}

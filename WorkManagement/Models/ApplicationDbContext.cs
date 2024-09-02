using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace WorkManagement.Models
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        #region DbSets

        public virtual DbSet<Models.Task> Tasks { get; set; }
        public virtual DbSet<Models.Reminder> Reminders { get; set; }

        #endregion
    }
}

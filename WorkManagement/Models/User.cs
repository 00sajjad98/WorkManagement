using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace WorkManagement.Models
{
    public class User : IdentityUser
    {
        #region Ctor

        public User()
        {
            Tasks = new HashSet<Models.Task>();
        }

        #endregion

        #region NavigationProperties

        [InverseProperty(nameof(Models.Task.User))]
        public virtual ICollection<Models.Task> Tasks { get; set; }

        #endregion
    }
}

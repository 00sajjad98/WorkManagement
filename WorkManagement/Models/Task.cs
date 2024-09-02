using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WorkManagement.Models
{
    public class Task
    {
        #region Constructor

        public Task()
        {
            Reminders = new HashSet<Reminder>();
        }

        #endregion

        #region Common Properties

        [Key]
        public string TaskId { get; set; }

        [Display(Name = "تاریخ ایجاد")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public DateTime DateCreated { get; set; }


        [Display(Name = "تاریخ آخرین تغییر")]
        public DateTime DateModified { get; set; }


        [Display(Name = "حذف شده؟")]
        public bool IsHide { get; set; }


        [Display(Name = "تاریخ حذف")]
        public DateTime DateOfHiding { get; set; }


        [Display(Name = "ایجاد شد توسط")]
        [MaxLength(50, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        public string CreatedDataBy { get; set; }


        [Display(Name = "تغییر یافت توسط")]
        [MaxLength(50, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        public string ModifiedDataBy { get; set; }

        #endregion

        #region Properties

        [Display(Name = "عنوان")]
        [MaxLength(50, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        public string Title { get; set; }


        [Display(Name = "توضیحات")]
        [MaxLength(450, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        public string? Description { get; set; }


        [Display(Name = "ثبت برای تاریخ")]
        public DateTime? SaveForThisDate { get; set; }


        [Display(Name = "انجام شده؟")]
        public bool IsCompleted { get; set; }


        public string UserId { get; set; }

        #endregion

        #region NavigationProperties

        [InverseProperty(nameof(Models.Reminder.Task))]
        public virtual ICollection<Reminder> Reminders { get; set; }

        [ForeignKey(nameof(UserId))]
        [InverseProperty(nameof(Models.User.Tasks))]
        public virtual User User { get; set; }

        #endregion
    }
}

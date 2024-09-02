using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WorkManagement.Models
{
    public class Reminder
    {
        #region Common Properties

        [Key]
        public string ReminderId { get; set; }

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

        [Display(Name = "برای کدام تسک")]
        [MaxLength(450, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        public string TaskId { get; set; }

        [Display(Name = "تاریخ یادآوری")]
        public DateTime ReminderDateAndTime{ get; set; }

        #endregion

        #region NavigationProperties

        [ForeignKey(nameof(TaskId))]
        [InverseProperty(nameof(Models.Task.Reminders))]
        public virtual Task Task{ get; set; }

        #endregion
    }
}

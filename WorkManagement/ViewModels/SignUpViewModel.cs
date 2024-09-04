using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace WorkManagement.ViewModels
{
	public class SignUpViewModel
	{
        #region Properties

        [Display(Name ="نام کاربری")]
        [Required(AllowEmptyStrings =false,ErrorMessage ="نام کاربری نمی تواند خالی باشد")]
        [MaxLength(100,ErrorMessage ="شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        public string UserName { get; set; }


		[EmailAddress(ErrorMessage="ایمیل به درستی وارد نشده است")]
		[Display(Name = "ایمیل")]
		[Required(AllowEmptyStrings = false, ErrorMessage = "ایمیل نمی تواند خالی باشد")]
		[MaxLength(500, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        [Remote("CheckEmailExists","Authentication",HttpMethod = "POST",ErrorMessage ="این ایمیل از قبل وجود دارد")]
		public string EmailAddress { get; set; }

		[Display(Name = "کلمه عبور")]
		[Required(AllowEmptyStrings = false, ErrorMessage = "کلمه عبور نمی تواند خالی باشد")]
		[MinLength(8, ErrorMessage = "شما کمتر از حد مجاز کاراکتر وارد کرده اید")]
		[DataType(DataType.Password)]
		public string Password { get; set; }


		[Display(Name = "تکرار کلمه عبور")]
		[Required(AllowEmptyStrings = false, ErrorMessage = "تکرار کلمه عبور نمی تواند خالی باشد")]
		[MinLength(8, ErrorMessage = "شما کمتر از حد مجاز کاراکتر وارد کرده اید")]
		[DataType(DataType.Password)]
		[Compare(nameof(Password),ErrorMessage ="کلمه عبور و تکرار کلمه عبور با هم مطابقت ندارد")]
		public string ConfirmPassword { get; set; }

        #endregion


    }
}

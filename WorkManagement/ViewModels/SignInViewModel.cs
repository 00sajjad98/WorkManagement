using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace WorkManagement.ViewModels
{
	public class SignInViewModel
	{
		#region Properties

		[EmailAddress(ErrorMessage = "ایمیل به درستی وارد نشده است")]
		[Display(Name = "ایمیل")]
		[Required(AllowEmptyStrings = false, ErrorMessage = "ایمیل نمی تواند خالی باشد")]
		[MaxLength(500, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
		public string EmailAddress { get; set; }


		[Display(Name = "کلمه عبور")]
		[Required(AllowEmptyStrings = false, ErrorMessage = "کلمه عبور نمی تواند خالی باشد")]
		[MinLength(8, ErrorMessage = "شما کمتر از حد مجاز کاراکتر وارد کرده اید")]
		[DataType(DataType.Password)]
		public string Password { get; set; }

		#endregion
	}
}

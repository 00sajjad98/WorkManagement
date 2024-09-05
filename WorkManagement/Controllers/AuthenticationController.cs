using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using WorkManagement.Models;
using WorkManagement.Services.Enums;
using WorkManagement.Services.Interfaces;
using WorkManagement.ViewModels;
using SignInResult = Microsoft.AspNetCore.Identity.SignInResult;
using Task = WorkManagement.Models.Task;

namespace WorkManagement.Controllers
{
	public class AuthenticationController : Controller
	{
		private readonly ApplicationDbContext _context;
		private readonly IAlertService _alertService;
		private readonly UserManager<User> _userManager;
		private readonly SignInManager<User> _signInManager;

		public AuthenticationController(ApplicationDbContext context, IAlertService alertService, UserManager<User> userManager, SignInManager<User> signInManager)
		{
			_context = context;
			_alertService = alertService;
			_userManager = userManager;
			_signInManager = signInManager;
		}


		#region Sign Up

		public IActionResult SingUp()
		{
			return View();
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> SingUp(SignUpViewModel signUpViewModel)
		{
			if (ModelState.IsValid)
			{
				if (!Regex.IsMatch(signUpViewModel.UserName, "^[a-zA-Z0-9]"))
				{
					TempData["alert"] = _alertService.ShowAlert(SweetAlertIcon.error, "پیغام خطا", "نام کاربری حتما باید انگلیسی وارد شود");
					return View(signUpViewModel);
				}

				signUpViewModel.UserName = signUpViewModel.UserName.Trim();

				if (signUpViewModel.EmailAddress is not null)
				{
					signUpViewModel.EmailAddress = signUpViewModel.EmailAddress.Trim().ToLower();
					User user = new User()
					{
						Email = signUpViewModel.EmailAddress,
						EmailConfirmed = true,
						UserName = signUpViewModel.UserName,
						AccessFailedCount = 0,
						ConcurrencyStamp = Guid.NewGuid().ToString(),
						Id = Guid.NewGuid().ToString(),
						LockoutEnabled = false,
						TwoFactorEnabled = false,
						SecurityStamp = Guid.NewGuid().ToString(),

					};
					IdentityResult result = await _userManager.CreateAsync(user, signUpViewModel.Password);
					if (result.Succeeded)
					{
						TempData["alert"] = _alertService.ShowAlert(SweetAlertIcon.success, "پیغام موفقیت آمیز", "ثبت نام با موفقیت انجام شد");
						return Redirect("/Login");
					}
					else
					{
						TempData["alert"] = _alertService.ShowAlert(SweetAlertIcon.error, "پیغام شکست عملیات", "ثبت نام موفقیت آمیز نبود");
						return View(signUpViewModel);
					}
				}

			}
			return View(signUpViewModel);
		}

		#endregion

		#region Sign In

		[HttpGet]
		[Route("Login")]
		public IActionResult Login(string returnUrl)
		{
			if (_signInManager.IsSignedIn(User))
			{
				return Redirect("/");
			}

			TempData["returnUrl"] = (string.IsNullOrEmpty(returnUrl)) ? null : returnUrl;
			return View();
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		[Route("Login")]
		public async Task<IActionResult> Login(SignInViewModel viewModel, string returnUrl)
		{
				User user = _userManager.Users.FirstOrDefault(e => e.Email == viewModel.EmailAddress);

				if (user == null)
				{
					TempData["alert"] =
						_alertService.ShowAlert(SweetAlertIcon.error, "پیغام خطا", "کاربری با این مشخصات یافت نشد");
					return View(viewModel);
				}

				bool checkPassword = await _userManager.CheckPasswordAsync(user, viewModel.Password);

				if (checkPassword == false)
				{
					TempData["alert"] =
						_alertService.ShowAlert(SweetAlertIcon.error, "پیغام خطا", "کاربری با این مشخصات یافت نشد");
					return View(viewModel);
				}

				SignInResult signInResult = await _signInManager.PasswordSignInAsync(user, viewModel.Password, true, false);

				if (signInResult == SignInResult.Success)
				{
					TempData["alert"] = _alertService.ShowAlert(SweetAlertIcon.success, "پیغام موفقیت آمیز",
						$"{user.UserName} عزیز خوش آمدید");
					if (Url.IsLocalUrl(returnUrl))
					{
						return Redirect(returnUrl);
					}
					else
					{
						return Redirect("/");
					}
				}
				else
				{
					TempData["alert"] = _alertService.ShowAlert(SweetAlertIcon.error, "پیغام خطا",
						"متاسفانه درخواست شما توسط سیستم رد شد");
					return View(viewModel);
				}
			}


        #endregion


        #region Sign Out

        [HttpPost]
        [Route("SignOut")]
        public async Task<IActionResult> SignOut()
        {
            if (_signInManager.IsSignedIn(User))
            {
                await _signInManager.SignOutAsync();
            }

            return Redirect("/Login");
        }
        #endregion

        #region CheckEmailExists
        [HttpPost]
		public bool CheckEmailExists(string EmailAddress)
		{
			if (_context.Users.Any(e => e.Email == EmailAddress))
			{
				return false;
			}
			else
			{
				return true;
			}
		}
		#endregion
	}
}

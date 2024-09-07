using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Security.Claims;
using WorkManagement.Models;
using WorkManagement.Services.Enums;
using WorkManagement.Services.Implementation;
using WorkManagement.Services.Interfaces;

namespace WorkManagement.Controllers
{
	[Authorize]
	public class HomeController : Controller
	{
		private readonly ILogger<HomeController> _logger;
		private readonly ApplicationDbContext _context;
		private readonly IHttpContextAccessor _httpContextAccessor;
		private readonly IAlertService _alertService;
		private readonly IDateTimeConverterService _dateTimeConverterService;

		private readonly IEmailSender _senderService;
		private readonly IRenderViewService _renderViewService;

		public HomeController(ILogger<HomeController> logger, ApplicationDbContext context, IHttpContextAccessor httpContextAccessor, IAlertService alertService, IDateTimeConverterService dateTimeConverterService, IEmailSender senderService, IRenderViewService renderViewService)
		{
			_logger = logger;
			_context = context;
			_httpContextAccessor = httpContextAccessor;
			_alertService = alertService;
			_dateTimeConverterService = dateTimeConverterService;
			_senderService = senderService;
			_renderViewService = renderViewService;
		}

		public async Task<IActionResult> Index()
		{
			var userId = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value;
			var reminders=await _context.Reminders.Include(e => e.Task).Where(e => e.Task.UserId == userId).ToListAsync();
			if (reminders is not null && reminders.Any())
			{
				foreach (var reminder in reminders)
				{
					if (reminder.ReminderDateAndTime.Date == DateTime.Now.Date)
					{
						User user = _context.Users.Single(e => e.Id == userId);
						string body = await _renderViewService.RenderToStringAsync("_SendEmailRemindering", user);
						_senderService.SendEmail(user.Email, "برنامه TODO", body);
                        _context.Reminders.Remove(reminder);
                        await _context.SaveChangesAsync();

                    }
				}
			}
			return View(await _context.Tasks.Where(e => e.UserId == userId).ToListAsync());
		}

		public async Task<IActionResult> CompletedTask(string taskId)
		{
			var task = await _context.Tasks.SingleAsync(e => e.TaskId == taskId);
			task.IsCompleted = true;
			_context.Tasks.Update(task);
			await _context.SaveChangesAsync();
			TempData["alert"] = _alertService.ShowAlert(SweetAlertIcon.success, "پیغام موفقیت آمیز", "عملیات با موفقیت انجام شد");
			return RedirectToAction(nameof(Index));
		}

		public IActionResult GetDataForReminder(string id)
		{
			// id means task id

			TempData["id"] = id;
			return PartialView();
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> GetDataForReminder(string id, string date)
		{
			var dated = _dateTimeConverterService.ConvertPersianDateToEnglishDate(date);
			Reminder reminder = new Reminder()
			{
				TaskId = id,
				ModifiedDataBy = User.Identity.Name,
				CreatedDataBy = User.Identity.Name,
				DateModified = DateTime.Now,
				DateCreated = DateTime.Now,
				ReminderDateAndTime = dated,
				IsHide = false,
				ReminderId = Guid.NewGuid().ToString()
			};

			await _context.Reminders.AddAsync(reminder);
			await _context.SaveChangesAsync();
			TempData["alert"] = _alertService.ShowAlert(SweetAlertIcon.success, "پیغام موفقیت آمیز", "عملیات با موفقیت انجام شد");
			return RedirectToAction(nameof(Index));
		}

		public IActionResult Privacy()
		{
			return View();
		}

	}
}

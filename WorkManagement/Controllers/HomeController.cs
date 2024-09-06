using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Security.Claims;
using WorkManagement.Models;
using WorkManagement.Services.Enums;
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

		public HomeController(ILogger<HomeController> logger, ApplicationDbContext context,IHttpContextAccessor httpContextAccessor, IAlertService alertService)
        {
            _logger = logger;
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _alertService = alertService;
        }

        public async Task<IActionResult> Index()
        {
			var userId = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value;
			return View(await _context.Tasks.Where(e=>e.UserId==userId).ToListAsync());
        }

        public async Task<IActionResult> CompletedTask(string taskId)
        {
           var task=await _context.Tasks.SingleAsync(e => e.TaskId == taskId);
            task.IsCompleted = true;
            _context.Tasks.Update(task);
         await   _context.SaveChangesAsync();
			TempData["alert"] = _alertService.ShowAlert(SweetAlertIcon.success, "پیغام موفقیت آمیز", "عملیات با موفقیت انجام شد");
            return RedirectToAction(nameof(Index));
		}

		public IActionResult Privacy()
        {
            return View();
        }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WorkManagement.Models;
using WorkManagement.Services.Enums;
using WorkManagement.Services.Interfaces;
using Task = WorkManagement.Models.Task;

namespace WorkManagement.Controllers
{
    [Authorize]
    public class TasksController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IAlertService _alertService;
        private readonly IDateTimeConverterService _dateTimeConverterService;

        public TasksController(ApplicationDbContext context, UserManager<User> userManager, RoleManager<IdentityRole> roleManager, IHttpContextAccessor httpContextAccessor, IAlertService alertService, IDateTimeConverterService dateTimeConverterService)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
            _httpContextAccessor = httpContextAccessor;
            _alertService = alertService;
            _dateTimeConverterService = dateTimeConverterService;
        }

        public async Task<IActionResult> Index()
        {
         
            var applicationDbContext = _context.Tasks.Include(t => t.User);
            var userId = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value;
            return View(await applicationDbContext.Where(e => e.UserId == userId).ToListAsync());
        }



        // GET: Tasks/Create
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TaskId,DateCreated,DateModified,IsHide,DateOfHiding,CreatedDataBy,ModifiedDataBy,Title,Description,SaveForThisDate,IsCompleted,UserId")] Task task)
        {
            if (string.IsNullOrEmpty(task.Description) || string.IsNullOrEmpty(task.Title) || task.SaveForThisDate == null)
            {
                TempData["alert"] = _alertService.ShowAlert(SweetAlertIcon.error, "پیغام خطا", "لطفا تمامی مقادیر را پر کنید");
                return View(task);
            }
            else
            {
                task.UserId = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value;
                task.IsCompleted = false;
                task.CreatedDataBy = User.Identity.Name;
                task.ModifiedDataBy = User.Identity.Name;
                task.DateCreated=DateTime.Now;
                task.DateModified=DateTime.Now;
                task.IsHide = false;
                task.TaskId = Guid.NewGuid().ToString();
                _context.Add(task);
                await _context.SaveChangesAsync();
                TempData["alert"] = _alertService.ShowAlert(SweetAlertIcon.success, "پیغام موفقیت آمیز", "عملیات با موفقیت انجام شد");
                return RedirectToAction(nameof(Index));
            }
        }


     
        // POST: Tasks/Delete/5
        [HttpGet]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task != null)
            {
                _context.Tasks.Remove(task);
            }

            await _context.SaveChangesAsync();
            TempData["alert"] = _alertService.ShowAlert(SweetAlertIcon.success, "پیغام موفقیت آمیز", "عملیات با موفقیت انجام شد");
            return RedirectToAction(nameof(Index));
        }

    }
}

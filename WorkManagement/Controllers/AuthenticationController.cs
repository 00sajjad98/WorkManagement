using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using WorkManagement.Models;

namespace WorkManagement.Controllers
{
	public class AuthenticationController : Controller
	{
		private readonly ApplicationDbContext _context;
        public AuthenticationController( ApplicationDbContext dbcontext)
        {
			_context = dbcontext;
        }
        public IActionResult SingUp()
		{
			return View();
		}

		[HttpPost]
		public bool CheckEmailExists(string Email)
		{
            if (_context.Users.Any(e=>e.Email==Email))
            {
				return true;
            }
			else
			{
				return false;
			}
        }
	}
}

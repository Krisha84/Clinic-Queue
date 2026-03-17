using Microsoft.AspNetCore.Mvc;

namespace ClinicQueue.Controllers
{
	public class DashboardController : Controller
	{
		public IActionResult Index()
		{

			if(HttpContext.Session.GetString("TOKEN") == null)
			{
				return RedirectToAction("Login", "Account");
			}

			ViewBag.Name = HttpContext.Session.GetString("NAME");
			ViewBag.Role = HttpContext.Session.GetString("ROLE");

			return View();
		}
	}
}

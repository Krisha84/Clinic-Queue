using ClinicQueue.Models;
using ClinicQueue.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ClinicQueue.Controllers
{
	public class AccountController : Controller
	{

		#region Configuration
		private readonly ApiService _api;

		public AccountController(ApiService api)
		{
			_api = api;
		}
		#endregion


		#region Login-GET
		public IActionResult Login()
		{
			return View();
		}
		#endregion


		#region Login-POST
		[HttpPost]
		public async Task<IActionResult> Login(LoginModel model)
		{

			if (!ModelState.IsValid)
			{
				return View(model);
			}

			var result = await _api.PostAsync<ApiResponse>("auth/login", 
				new { 
					email = model.Email, 
					password = model.Password 
				});

			if(result != null && result.token != null)
			{
				HttpContext.Session.SetString("TOKEN", result.token);
				HttpContext.Session.SetString("NAME", result.user.name);
				HttpContext.Session.SetString("ROLE", result.user.role);

				return RedirectToAction("Index", "Dashboard");
			}

			ViewBag.Error = "Invalid Login !!";

			return View();
		}
		#endregion


		#region Logout
		public async Task<IActionResult> Logout()
		{
			HttpContext.Session.Clear();
			return RedirectToAction("Login");
		}
		#endregion

	}
}

using ClinicQueue.Models;
using ClinicQueue.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClinicQueue.Controllers
{
	public class AdminController : Controller
	{

		#region Configuration
		private readonly ApiService _api;

		public AdminController(ApiService api)
		{
			_api = api;
		}
		#endregion


		#region Clinics
		public async Task<IActionResult> Clinic()
		{
			var data = await _api.GetAsync<dynamic>("admin/clinic");
			return View(data);
		}
		#endregion


		#region Users
		public async Task<IActionResult> Users()
		{
			var users = await _api.GetAsync<dynamic>("admin/users");
			return View(users);
		}
		#endregion

		#region AddUSer-GET
		public IActionResult AddUser()
		{
			return View();
		}
		#endregion


		#region AddUser-POST
		[HttpPost]
		public IActionResult AddUser(UserModel model)
		{
			if (ModelState.IsValid)
			{
				TempData["Success"] = "User added successfully";

				return RedirectToAction("Users");
			}

			return View(model);
		}
		#endregion

	}
}
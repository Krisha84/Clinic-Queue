using ClinicQueue.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClinicQueue.Controllers
{
	public class DoctorController : Controller
	{

		#region Configuration
		private readonly ApiService _api;

		public DoctorController(ApiService api)
		{
			_api = api;
		}
		#endregion

		public async Task<IActionResult> Queue()
		{
			var data = await _api.GetAsync<dynamic>("doctor/queue");

			return View(data);
		}
	}
}

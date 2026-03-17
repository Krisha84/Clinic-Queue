using ClinicQueue.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClinicQueue.Controllers
{
	public class PatientController : Controller
	{

		#region Configuration
		private readonly ApiService _api;
		public PatientController(ApiService api)
		{
			_api = api;
		}
		#endregion


		#region Book-GET
		public IActionResult Book()
		{
			return View();
		}
		#endregion


		#region Book-POST
		[HttpPost]
		public async Task<IActionResult> Book(string date, string slot)
		{
			await _api.PostAsync<dynamic>("appointments",
				new
				{
					appointmentDate = date,
					timeSlot = slot
				});

			return RedirectToAction("MyAppointments");
		}
		#endregion


		#region MyAppointments
		public async Task<IActionResult> MyAppointments()
		{
			var data = await _api.GetAsync<dynamic>("appointments/my");

			return View(data);
		}
		#endregion

	}
}

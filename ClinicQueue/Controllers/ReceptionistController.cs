using ClinicQueue.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClinicQueue.Controllers
{
	public class ReceptionistController : Controller
	{

		#region Configuration
		private readonly ApiService _api;

		public ReceptionistController(ApiService api)
		{
			_api = api;
		}
		#endregion


		#region Queue
		public async Task<IActionResult> Queue(string date)
		{
			var data = await _api.GetAsync<dynamic>($"queue?date={date}");

			return View(data);
		}
		#endregion


		#region Update
		public async Task<IActionResult> Update(int id, string status)
		{

			 await _api.PatchAsync($"queue/{id}",
					new
					{
						status = status
					});

			return RedirectToAction("Queue");
		}
		#endregion

	}
}

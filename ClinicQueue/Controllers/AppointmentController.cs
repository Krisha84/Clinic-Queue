using ClinicQueue.Models;
using Microsoft.AspNetCore.Mvc;

namespace ClinicQueue.Controllers
{
	public class AppointmentController : Controller
	{
		#region
		public IActionResult Details(int id)
		{
			var appointment = new AppointmentModel
			{
				id = id,
				appointmentDate = "28-20-2026",
				timeSlot = "10:00 - 10:15",
				queueEntry = new QueueEntry
				{
					tokenNumber = 12,
					status = "Waiting"
				}
			};

			return View(appointment);
		}
		#endregion
	}
}
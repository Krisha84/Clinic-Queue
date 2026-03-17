namespace ClinicQueue.Models
{
	public class QueueModel
	{

		public int id { get; set; }

		public int tokenNumber { get; set; }

		public string status { get; set; }

		public AppointmentModel appointment { get; set; }
	}
}
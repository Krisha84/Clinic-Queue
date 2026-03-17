namespace ClinicQueue.Models
{
	public class AppointmentModel
	{
		public int id { get; set; }

		public string appointmentDate { get; set; }

		public string timeSlot { get; set; }

		public string status { get; set; }

		public QueueEntry queueEntry { get; set; } 
	}

	public class QueueEntry
	{
		public int id { get; set; }

		public int tokenNumber { get; set; }

		public string status { get; set; }
	}

}
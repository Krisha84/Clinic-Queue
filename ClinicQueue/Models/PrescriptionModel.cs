namespace ClinicQueue.Models
{
	public class Medicine
	{
		public string name { get; set; }

		public string dosage { get; set; }

		public string duration { get; set; }
	}

	public class PrescriptionRequest
	{
		public List<Medicine> medicines { get; set; }

		public string notes { get; set; }
	}

}
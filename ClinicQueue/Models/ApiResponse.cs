namespace ClinicQueue.Models
{
	public class ApiResponse
	{

		public string token { get; set; }

		public UserModel user { get; set; }

	}

	public class ApiResponse<T>
	{
		public List<T> data { get; set; }
	}

}
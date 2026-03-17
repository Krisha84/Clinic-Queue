using Newtonsoft.Json;
using System.Text;

namespace ClinicQueue.Services
{
	public class ApiService
	{

		#region Configuration
		private readonly IHttpContextAccessor _http;
		private readonly HttpClient _client;

		public ApiService(HttpClient client,
			IHttpContextAccessor http)
		{
			_client = client;
			_http = http;

			_client.BaseAddress =
				new Uri("https://cmsback.sampaarsh.cloud/");
		}
		#endregion

		private void AddToken()
		{
			var token =
				_http.HttpContext.Session.GetString("TOKEN");

			if (!string.IsNullOrEmpty(token))
			{
				_client.DefaultRequestHeaders.Authorization =
					new System.Net.Http.Headers
					.AuthenticationHeaderValue("Bearer", token);
			}
		}

		public async Task<T> GetAsync<T>(string url)
		{
			AddToken();

			var response = await _client.GetAsync(url);
			var json = await response.Content.ReadAsStringAsync();

			Console.WriteLine(json);

			return JsonConvert.DeserializeObject<T>(json);
		}

		public async Task<T> PostAsync<T>(string url, object data)
		{
			AddToken();

			var content = new StringContent(
				JsonConvert.SerializeObject(data),
				Encoding.UTF8,
				"application/json");

			var response = await _client.PostAsync(url, content);
			var json = await response.Content.ReadAsStringAsync();

			return JsonConvert.DeserializeObject<T>(json);
		}

		public async Task PatchAsync(string url, object data)
		{
			AddToken();

			var request = new HttpRequestMessage(
				new HttpMethod("PATCH"), url);

			request.Content = new StringContent(
				JsonConvert.SerializeObject(data),
				Encoding.UTF8,
				"application/json");

			await _client.SendAsync(request);
		}
	}
}
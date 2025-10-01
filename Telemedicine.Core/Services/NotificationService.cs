using System.Net.Http.Headers;
using System.Text.Json;
using Telemedicine.Core.Helper;
using Telemedicine.Domain.Models;

namespace Telemedicine.Core.Services
{
    public class NotificationService
    {
        private readonly HttpClient _httpClient;

        public NotificationService()
        {
            _httpClient = new HttpClient()
            {
                BaseAddress = new Uri(ApiHelper.BaseUrl)
            };
        }

        private async Task<string> GetTokenAsync()
        {
            var token = await SecureStorage.GetAsync("auth_token");
            if (string.IsNullOrEmpty(token))
                throw new Exception("Token is missing. Please login first.");
            return token;
        }

        public async Task<NotificationRequest?> AddConsultationAsync(NotificationRequest request)
        {
            try
            {
                var token = await GetTokenAsync();

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Accept.Add(
                    new MediaTypeWithQualityHeaderValue("application/x-www-form-urlencoded"));
                _httpClient.DefaultRequestHeaders.Add("token", token);

                var formData = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("Name", request.Name),
                    new KeyValuePair<string, string>("Disease", request.Disease),
                    new KeyValuePair<string, string>("Address", request.Address),
                    new KeyValuePair<string, string>("Description", request.Description)
                });

                var response = await _httpClient.PostAsync("api/Doctor/AddConsultation", formData);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();

                return JsonSerializer.Deserialize<NotificationRequest>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                return null;
            }
        }
    }
}

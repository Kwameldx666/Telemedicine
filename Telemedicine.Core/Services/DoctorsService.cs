using System.Net.Http.Headers;
using System.Text.Json;
using Telemedicine.Core.Helper;
using Telemedicine.Domain.Models;

namespace Telemedicine.Core.Services
{
    public class DoctorsService
    {
        private readonly HttpClient _httpClient;

        public DoctorsService()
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

        public async Task<List<Doctor>> GetDoctorsAsync()
        {
            try
            {
                var token = await GetTokenAsync();

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Accept.Add(
                    new MediaTypeWithQualityHeaderValue("application/x-www-form-urlencoded"));
                _httpClient.DefaultRequestHeaders.Add("token", token);

                var response = await _httpClient.GetAsync("api/Doctor/GetDoctorList");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();

                var doctors = JsonSerializer.Deserialize<List<Doctor>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                return doctors ?? new List<Doctor>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                return new List<Doctor>();
            }
        }

        public async Task<Doctor?> GetDoctorByIdAsync(int id)
        {
            try
            {
                var token = await GetTokenAsync();

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Accept.Add(
                    new MediaTypeWithQualityHeaderValue("application/x-www-form-urlencoded"));
                _httpClient.DefaultRequestHeaders.Add("token", token);

                var response = await _httpClient.GetAsync($"api/Doctor/GetDoctor/{id}");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();

                var doctor = JsonSerializer.Deserialize<Doctor>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                return doctor;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                return null;
            }
        }
    }
}

using Newtonsoft.Json;
using System.Net;
using Telemedicine.Core.Helper;
using Telemedicine.Domain.Models;

public class AuthentificationService
{
    private const string TokenKey = "auth_token";
    private readonly HttpClient _httpClient;

    public AuthentificationService()
    {
        _httpClient = new HttpClient()
        {
            BaseAddress = new Uri(ApiHelper.BaseUrl)
        };
    }

    public async Task<bool> LoginUserAsync(LoginModel loginModel)
    {
        if (loginModel == null) return false;

        var form = new Dictionary<string, string>()
        {
            { "Email", loginModel.Email },
            { "Password", loginModel.Password }
        };

        var content = new FormUrlEncodedContent(form);
        var response = await _httpClient.PostAsync("api/Login/UserAuth", content);
        var responseInfo = await response.Content.ReadAsStringAsync();

        await Shell.Current.DisplayAlert("Info", responseInfo, "ok");

        if (response.IsSuccessStatusCode)
        {
            var auth = JsonConvert.DeserializeObject<AuthResponse>(responseInfo);
            if (auth?.Status == "SUCCESS")
            {
                var token = auth.Message;
                await SecureStorage.SetAsync(TokenKey, token);
                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("token", token);
                return true;
            }
        }
        return false;
    }

    public async Task<UserProfile> GetProfileAsync()
    {
        var token = await SecureStorage.GetAsync(TokenKey);
        if (token == null)
            throw new Exception("Token is null");

        _httpClient.DefaultRequestHeaders.Clear();
        _httpClient.DefaultRequestHeaders.Add("token", token);

        var response = await _httpClient.GetAsync("api/Profile/GetProfile");
        var json = await response.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<UserProfile>(json);
    }

    public async Task<bool> RegisterUserAsync(LoginModel req)
    {
        var form = new Dictionary<string, string>
        {
            { "FullName", req.FullName },
            { "Birthday", req.Birthday },
            { "Email", req.Email },
            { "Phone", req.PhoneNumber },
            { "Address", req.Address },
            { "Location", req.Location },
            { "Username", req.Username },
            { "Password", req.Password },
            { "Base64Photo", req.Base64Photo ?? "" }
        };

        var content = new FormUrlEncodedContent(form);
        var response = await _httpClient.PostAsync("api/Register/UserReg", content);

        var responseInfo = await response.Content.ReadAsStringAsync();
        await Shell.Current.DisplayAlert("Info", responseInfo, "ok");

        return response.StatusCode == HttpStatusCode.Created;
    }

    public void Logout()
    {
        SecureStorage.Remove(TokenKey);
        _httpClient.DefaultRequestHeaders.Clear();
    }
}

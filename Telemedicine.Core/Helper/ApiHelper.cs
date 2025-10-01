namespace Telemedicine.Core.Helper
{
    public static class ApiHelper
    {
        public const string TokenKey = "auth_token";
        public static readonly string BaseUrl = "http://localhost:35745/";
        public static async Task<string?> GetTokenAsync()
        {
            return await SecureStorage.GetAsync(TokenKey);
        }
        public static async Task SetTokenAsync(string token)
        {
            await SecureStorage.SetAsync(TokenKey, token);
        }

        public static async Task ClearTokenAsync()
        {
            SecureStorage.Remove(TokenKey);
            await Task.CompletedTask;
        }
    }
}

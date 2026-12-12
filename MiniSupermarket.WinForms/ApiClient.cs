using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

internal static class ApiClient
{
    private static readonly HttpClient Client = new()
    {
        BaseAddress = new Uri("http://localhost:5080/api/")
    };

    public static async Task<bool> LoginAsync(string username, string password)
    {
        Client.DefaultRequestHeaders.Authorization = null;

        var response = await Client.PostAsJsonAsync(
            "auth/login",
            new { Username = username, Password = password });

        if (!response.IsSuccessStatusCode)
        {
            SessionManager.Clear();
            return false;
        }

        var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
        if (result is null || string.IsNullOrWhiteSpace(result.Token))
        {
            SessionManager.Clear();
            return false;
        }

        SessionManager.JwtToken = result.Token;
        SessionManager.CurrentRole = result.Role ?? string.Empty;
        ApplyAuthorizationHeader();
        return true;
    }

    public static async Task<T?> Get<T>(string path)
    {
        ApplyAuthorizationHeader();
        return await Client.GetFromJsonAsync<T>(path);
    }

    public static async Task<HttpResponseMessage> PostAsJsonAsync(
        string path,
        object payload)
    {
        ApplyAuthorizationHeader();
        return await Client.PostAsJsonAsync(path, payload);
    }

    public static async Task<HttpResponseMessage> PutAsJsonAsync(
        string path,
        object payload)
    {
        ApplyAuthorizationHeader();
        return await Client.PutAsJsonAsync(path, payload);
    }

    public static async Task<HttpResponseMessage> DeleteAsync(string path)
    {
        ApplyAuthorizationHeader();
        return await Client.DeleteAsync(path);
    }

    private static void ApplyAuthorizationHeader()
    {
        Client.DefaultRequestHeaders.Authorization =
            string.IsNullOrWhiteSpace(SessionManager.JwtToken)
                ? null
                : new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
    }

    private sealed class LoginResponse
    {
        public string? Token { get; set; }
        public string? Role { get; set; }
    }
}

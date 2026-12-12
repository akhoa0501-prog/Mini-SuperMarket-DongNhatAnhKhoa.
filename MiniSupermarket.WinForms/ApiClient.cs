using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

internal static class ApiClient
{
    public static readonly HttpClient Client = new() { BaseAddress = new Uri("http://localhost:5080/api/") };
    public static async Task<T?> Get<T>(string path) => await Client.GetFromJsonAsync<T>(path);
}

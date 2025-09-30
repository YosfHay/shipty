using System.Net.Http;
using System.Net.Http.Json;
using Microsoft.Maui.Storage;

namespace Shiftify.Mobile;

public class ApiService
{
    private readonly HttpClient _http;
    public ApiService(HttpClient http) { _http = http; }

    public async Task<dynamic> LoginAsync(string email, string password)
    {
        var resp = await _http.PostAsJsonAsync("/api/auth/login", new { Email = email, Password = password });
        resp.EnsureSuccessStatusCode();
        var obj = await resp.Content.ReadFromJsonAsync<dynamic>();
        // Save JWT in SecureStorage
        await SecureStorage.SetAsync("jwt", (string)obj.access);
        return obj;
    }

    public async Task LogoutAsync()
    {
        SecureStorage.Remove("jwt");
    }

    public async Task<List<ShiftDto>> GetShiftsAsync()
    {
        var token = await SecureStorage.GetAsync("jwt");
        if (string.IsNullOrEmpty(token)) throw new Exception("Not logged in");

        _http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        var items = await _http.GetFromJsonAsync<List<ShiftDto>>("/api/shifts");
        return items ?? new List<ShiftDto>();
    }

    public record ShiftDto(int Id, DateTime Start, DateTime End, string Position, UserDto? AssignedUser);
    public record UserDto(int Id, string Name);
}

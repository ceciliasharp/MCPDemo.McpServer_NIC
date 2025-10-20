using MCPDemo.McpServer.Models;
using System.Text;
using System.Text.Json;

namespace MCPDemo.McpServer.Services;

public class ApiService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly JsonSerializerOptions _jsonOptions;

    public ApiService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
    }

    private string GetApiBaseUrl()
    {
        return _configuration["ApiBaseUrl"] ?? "http://localhost:5000";
    }

    public async Task<List<Issue>> GetAllIssuesAsync(IssueStatus? status = null)
    {
        var url = $"{GetApiBaseUrl()}/api/issues";
        if (status.HasValue)
        {
            url += $"?status={status.Value}";
        }

        Console.WriteLine($"Requesting URL: {url}");
        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<Issue>>(content, _jsonOptions) ?? new List<Issue>();
    }

    public async Task<Issue?> GetIssueByIdAsync(int id)
    {
        var url = $"{GetApiBaseUrl()}/api/issues/{id}";

        var response = await _httpClient.GetAsync(url);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<Issue>(content, _jsonOptions);
    }

    public async Task<Issue?> CreateIssueAsync(Issue issue)
    {
        var url = $"{GetApiBaseUrl()}/api/issues";
        var json = JsonSerializer.Serialize(issue, _jsonOptions);
        var stringContent = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync(url, stringContent);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<Issue>(content, _jsonOptions);
    }

    public async Task<Issue?> UpdateIssueStatusAsync(int id, IssueStatus status)
    {
        var url = $"{GetApiBaseUrl()}/api/issues?status={status}";
        var json = JsonSerializer.Serialize(id, _jsonOptions);
        var stringContent = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.PutAsync(url, stringContent);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<Issue>(content, _jsonOptions);
    }

    public async Task<Issue?> AddCommentAsync(int id, string comment)
    {
        var url = $"{GetApiBaseUrl()}/api/issues/{id}/comments";
        var json = JsonSerializer.Serialize(comment, _jsonOptions);
        var stringContent = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync(url, stringContent);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<Issue>(content, _jsonOptions);
    }

    public async Task<bool> DeleteIssueAsync(int id)
    {
        var url = $"{GetApiBaseUrl()}/api/issues/{id}";

        var response = await _httpClient.DeleteAsync(url);
        return response.IsSuccessStatusCode;
    }
}

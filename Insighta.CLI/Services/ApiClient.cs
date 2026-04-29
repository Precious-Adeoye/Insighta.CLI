using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Insighta.CLI.Services
{
    internal class ApiClient
    {
        private readonly HttpClient _httpClient;
        private string? _accessToken;

        public ApiClient(string baseUrl)
        {
            _httpClient = new HttpClient { BaseAddress = new Uri(baseUrl) };
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "InsightaCLI/1.0");
        }

        public void SetAccessToken(string token)
        {
            _accessToken = token;
            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }

        public async Task<HttpResponseMessage> GetAsync(string endpoint)
        {
            return await _httpClient.GetAsync(endpoint);
        }

        public async Task<T?> GetAsync<T>(string endpoint)
        {
            var response = await _httpClient.GetAsync(endpoint);
            if (!response.IsSuccessStatusCode)
                return default;

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<T>(json);
        }

        public async Task<bool> RefreshTokenAsync(string refreshToken)
        {
            var content = new StringContent("", Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("/api/auth/refresh", content);

            if (!response.IsSuccessStatusCode)
                return false;

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var newToken = doc.RootElement.GetProperty("access_token").GetString();

            if (!string.IsNullOrEmpty(newToken))
            {
                SetAccessToken(newToken);
                return true;
            }

            return false;
        }
    }
}

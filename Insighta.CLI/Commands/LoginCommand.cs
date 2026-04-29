using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.CommandLine;
using System.Threading.Tasks;
using Insighta.CLI.Services;
using Insighta.CLI.Models;
using System.Text.Json;

namespace Insighta.CLI.Commands
{
    public static class LoginCommand
    {
        private const string API_BASE_URL = "https://braylee-argentiferous-soaringly.ngrok-free.dev/"; // CHANGE THIS

        public static Command Create()
        {
            var command = new Command("login", "Authenticate with GitHub");

            command.SetHandler(async () =>
            {
                Console.WriteLine("🔐 Insighta Labs+ Login\n");

                // Start device flow
                using var httpClient = new HttpClient();

                // Step 1: Request device code
                var deviceResponse = await httpClient.PostAsync(
                    "https://github.com/login/device/code",
                    new FormUrlEncodedContent(new[]
                    {
                    new KeyValuePair<string, string>("client_id", "YOUR_GITHUB_CLIENT_ID"),
                    new KeyValuePair<string, string>("scope", "user:email")
                    })
                );

                var deviceJson = await deviceResponse.Content.ReadAsStringAsync();
                using var deviceDoc = JsonDocument.Parse(deviceJson);

                var deviceCode = deviceDoc.RootElement.GetProperty("device_code").GetString();
                var userCode = deviceDoc.RootElement.GetProperty("user_code").GetString();
                var verificationUri = deviceDoc.RootElement.GetProperty("verification_uri").GetString();
                var interval = deviceDoc.RootElement.GetProperty("interval").GetInt32();

                // Step 2: Show user code
                Console.WriteLine($"1. Go to: {verificationUri}");
                Console.WriteLine($"2. Enter code: {userCode}");
                Console.WriteLine("\nWaiting for authentication...");

                // Step 3: Poll for token
                string? accessToken = null;
                for (int i = 0; i < 30; i++) // 5 minutes max
                {
                    await Task.Delay(interval * 1000);

                    var pollResponse = await httpClient.PostAsync(
                        "https://github.com/login/oauth/access_token",
                        new FormUrlEncodedContent(new[]
                        {
                        new KeyValuePair<string, string>("client_id", "YOUR_GITHUB_CLIENT_ID"),
                        new KeyValuePair<string, string>("device_code", deviceCode!),
                        new KeyValuePair<string, string>("grant_type", "urn:ietf:params:oauth:grant-type:device_code")
                        })
                    );

                    var pollJson = await pollResponse.Content.ReadAsStringAsync();
                    if (pollJson.Contains("access_token"))
                    {
                        var parsed = System.Web.HttpUtility.ParseQueryString(pollJson);
                        accessToken = parsed["access_token"];
                        break;
                    }
                }

                if (string.IsNullOrEmpty(accessToken))
                {
                    Console.WriteLine("❌ Authentication failed or timed out.");
                    return;
                }

                // Step 4: Get user info from GitHub
                httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("InsightaCLI");
                httpClient.DefaultRequestHeaders.Authorization = new("Bearer", accessToken);

                var userResponse = await httpClient.GetAsync("https://api.github.com/user");
                var userJson = await userResponse.Content.ReadAsStringAsync();
                using var userDoc = JsonDocument.Parse(userJson);

                var githubId = userDoc.RootElement.GetProperty("id").GetInt64();
                var name = userDoc.RootElement.GetProperty("login").GetString() ?? "unknown";

                // Step 5: Get backend tokens
                var backendResponse = await httpClient.GetAsync($"{API_BASE_URL}/api/auth/github-callback-dev?github_token={accessToken}");
                var backendJson = await backendResponse.Content.ReadAsStringAsync();

                if (!backendResponse.IsSuccessStatusCode)
                {
                    Console.WriteLine($"❌ Backend authentication failed: {backendJson}");
                    return;
                }

                using var backendDoc = JsonDocument.Parse(backendJson);
                var jwtToken = backendDoc.RootElement.GetProperty("access_token").GetString();
                var refreshToken = backendDoc.RootElement.GetProperty("refresh_token").GetString();

                // Step 6: Save credentials
                var credentials = new Credentials
                {
                    AccessToken = jwtToken!,
                    RefreshToken = refreshToken!,
                    ExpiresAt = DateTime.UtcNow.AddMinutes(15),
                    UserId = githubId.ToString(),
                    UserName = name
                };

                var store = new CredentialStore();
                await store.SaveAsync(credentials);

                Console.WriteLine($"\n✅ Login successful! Welcome, {name}!");
                Console.WriteLine($"   Credentials saved to ~/.insighta/credentials.json");
            });

            return command;

        }
    }
}

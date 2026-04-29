using Insighta.CLI.Services;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.CommandLine;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Insighta.CLI.Commands
{
    public static class SearchCommand
    {
        private const string API_BASE_URL = "https://braylee-argentiferous-soaringly.ngrok-free.dev/"; // CHANGE THIS

        public static Command Create()
        {
            var command = new Command("search", "Natural language search");

            var queryArgument = new Argument<string>("query", "Natural language query (e.g., 'young males from nigeria')");
            var limitOption = new Option<int>("--limit", () => 20, "Number of results (max 50)");

            command.AddArgument(queryArgument);
            command.AddOption(limitOption);

            command.SetHandler(async (query, limit) =>
            {
                var store = new CredentialStore();
                var creds = await store.LoadAsync();

                if (creds == null || creds.IsExpired)
                {
                    Console.WriteLine("❌ Not logged in or session expired. Run 'insighta login' first.");
                    return;
                }

                var url = $"{API_BASE_URL}/api/v2/profiles/search?q={Uri.EscapeDataString(query)}&limit={limit}";

                var client = new ApiClient(API_BASE_URL);
                client.SetAccessToken(creds.AccessToken);

                var response = await client.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"❌ API error: {response.StatusCode}");
                    return;
                }

                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);

                var table = new Table();
                table.AddColumn("Name");
                table.AddColumn("Gender");
                table.AddColumn("Age");
                table.AddColumn("Country");

                var items = doc.RootElement.GetProperty("data").EnumerateArray();

                foreach (var item in items)
                {
                    var name = item.GetProperty("name").GetString();
                    var gender = item.GetProperty("gender").GetString();
                    var age = item.GetProperty("age").GetInt32();
                    var country = item.GetProperty("country_name").GetString();

                    table.AddRow(name ?? "N/A", gender ?? "N/A", age.ToString(), country ?? "N/A");
                }

                AnsiConsole.Write(table);

            }, queryArgument, limitOption);

            return command;
        }
    }
}

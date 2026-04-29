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
    public static class ProfilesCommand
    {
        private const string API_BASE_URL = "https://braylee-argentiferous-soaringly.ngrok-free.dev/"; // CHANGE THIS

        public static Command Create()
        {
            var command = new Command("profiles", "Query profiles with filters");

            var genderOption = new Option<string>("--gender", "Filter by gender (male/female)");
            var ageGroupOption = new Option<string>("--age-group", "Filter by age group (child/teenager/adult/senior)");
            var countryOption = new Option<string>("--country", "Filter by country code (NG, KE, ZA, etc.)");
            var minAgeOption = new Option<int>("--min-age", "Minimum age");
            var maxAgeOption = new Option<int>("--max-age", "Maximum age");
            var limitOption = new Option<int>("--limit", () => 20, "Number of results (max 50)");
            var pageOption = new Option<int>("--page", () => 1, "Page number");

            command.AddOption(genderOption);
            command.AddOption(ageGroupOption);
            command.AddOption(countryOption);
            command.AddOption(minAgeOption);
            command.AddOption(maxAgeOption);
            command.AddOption(limitOption);
            command.AddOption(pageOption);

            command.SetHandler(async (gender, ageGroup, country, minAge, maxAge, limit, page) =>
            {
                // Load credentials
                var store = new CredentialStore();
                var creds = await store.LoadAsync();

                if (creds == null || creds.IsExpired)
                {
                    Console.WriteLine("❌ Not logged in or session expired. Run 'insighta login' first.");
                    return;
                }

                // Build query
                var query = new List<string>();
                if (!string.IsNullOrEmpty(gender)) query.Add($"gender={gender}");
                if (!string.IsNullOrEmpty(ageGroup)) query.Add($"age_group={ageGroup}");
                if (!string.IsNullOrEmpty(country)) query.Add($"country_id={country.ToUpper()}");
                if (minAge > 0) query.Add($"min_age={minAge}");
                if (maxAge > 0) query.Add($"max_age={maxAge}");
                query.Add($"limit={limit}");
                query.Add($"page={page}");

                var url = $"{API_BASE_URL}/api/v2/profiles?{string.Join("&", query)}";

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
                var root = doc.RootElement;
                var data = root.GetProperty("data");
                var items = data.GetProperty("items");
                var pagination = data.GetProperty("pagination");

                // Display results
                Console.WriteLine($"\n📊 Results (Page {pagination.GetProperty("current_page").GetInt32()} of {pagination.GetProperty("total_pages").GetInt32()})");
                Console.WriteLine($"   Total: {pagination.GetProperty("total_items").GetInt32()} profiles\n");

                var table = new Table();
                table.AddColumn("Name");
                table.AddColumn("Gender");
                table.AddColumn("Age");
                table.AddColumn("Age Group");
                table.AddColumn("Country");
                table.AddColumn("Confidence");

                foreach (var item in items.EnumerateArray())
                {
                    var name = item.GetProperty("name").GetString();
                    var genderVal = item.GetProperty("gender").GetString();
                    var age = item.GetProperty("age").GetInt32();
                    var ageGroupVal = item.GetProperty("age_group").GetString();
                    var countryName = item.GetProperty("country_name").GetString();
                    var confidence = item.GetProperty("gender_probability").GetDouble() * 100;

                    var genderIcon = genderVal == "male" ? "👨" : "👩";

                    table.AddRow(
                        name ?? "N/A",
                        $"{genderIcon} {genderVal ?? "N/A"}",
                        age.ToString(),
                        ageGroupVal ?? "N/A",
                        countryName ?? "N/A",
                        $"{confidence:F0}%"
                    );
                }

                AnsiConsole.Write(table);

            }, genderOption, ageGroupOption, countryOption, minAgeOption, maxAgeOption, limitOption, pageOption);

            return command;
        }

    }
}

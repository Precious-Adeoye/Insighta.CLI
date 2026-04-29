using Insighta.CLI.Services;
using System;
using System.Collections.Generic;
using System.CommandLine;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Insighta.CLI.Commands
{
    public static class ExportCommand
    {
        private const string API_BASE_URL = "https://braylee-argentiferous-soaringly.ngrok-free.dev/"; // CHANGE THIS

        public static Command Create()
        {
            var command = new Command("export", "Export profiles to CSV");

            var genderOption = new Option<string>("--gender", "Filter by gender");
            var ageGroupOption = new Option<string>("--age-group", "Filter by age group");
            var countryOption = new Option<string>("--country", "Filter by country");
            var outputOption = new Option<string>("--output", () => "insighta_export.csv", "Output file name");

            command.AddOption(genderOption);
            command.AddOption(ageGroupOption);
            command.AddOption(countryOption);
            command.AddOption(outputOption);

            command.SetHandler(async (gender, ageGroup, country, output) =>
            {
                var store = new CredentialStore();
                var creds = await store.LoadAsync();

                if (creds == null || creds.IsExpired)
                {
                    Console.WriteLine("❌ Not logged in or session expired. Run 'insighta login' first.");
                    return;
                }

                var query = new List<string>();
                if (!string.IsNullOrEmpty(gender)) query.Add($"gender={gender}");
                if (!string.IsNullOrEmpty(ageGroup)) query.Add($"age_group={ageGroup}");
                if (!string.IsNullOrEmpty(country)) query.Add($"country_id={country.ToUpper()}");

                var url = $"{API_BASE_URL}/api/export/csv?{string.Join("&", query)}";

                var client = new ApiClient(API_BASE_URL);
                client.SetAccessToken(creds.AccessToken);

                var response = await client.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"❌ Export failed: {response.StatusCode}");
                    return;
                }

                var content = await response.Content.ReadAsByteArrayAsync();
                await File.WriteAllBytesAsync(output, content);

                Console.WriteLine($"✅ Exported to {output}");

            }, genderOption, ageGroupOption, countryOption, outputOption);

            return command;
        }
    }
}

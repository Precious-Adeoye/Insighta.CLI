using Insighta.CLI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Insighta.CLI.Services
{
    internal class CredentialStore
    {

        private readonly string _credentialsPath;

        public CredentialStore()
        {
            var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            var insightaDir = Path.Combine(home, ".insighta");

            if (!Directory.Exists(insightaDir))
                Directory.CreateDirectory(insightaDir);

            _credentialsPath = Path.Combine(insightaDir, "credentials.json");
        }

        public async Task SaveAsync(Credentials credentials)
        {
            var json = JsonSerializer.Serialize(credentials, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(_credentialsPath, json);

            // Set secure file permissions (Unix only)
            if (Environment.OSVersion.Platform == PlatformID.Unix)
            {
                File.SetUnixFileMode(_credentialsPath, UnixFileMode.UserRead | UnixFileMode.UserWrite);
            }

        }

        public async Task<Credentials?> LoadAsync()
        {
            if (!File.Exists(_credentialsPath))
                return null;

            var json = await File.ReadAllTextAsync(_credentialsPath);
            return JsonSerializer.Deserialize<Credentials>(json);
        }

        public void Delete()
        {
            if (File.Exists(_credentialsPath))
                File.Delete(_credentialsPath);
        }
    }
}

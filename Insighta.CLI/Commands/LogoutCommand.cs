using Insighta.CLI.Services;
using System;
using System.Collections.Generic;
using System.CommandLine;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Insighta.CLI.Commands
{
    public static class LogoutCommand
    {
        public static Command Create()
        {
            var command = new Command("logout", "Clear stored credentials");

            command.SetHandler(async () =>
            {
                var store = new CredentialStore();
                store.Delete();

                Console.WriteLine("✅ Logged out successfully. Credentials removed.");
            });

            return command;
        }
    }
}

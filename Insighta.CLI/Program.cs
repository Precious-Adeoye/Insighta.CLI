using Insighta.CLI.Commands;
using System.CommandLine;

namespace Insighta.CLI
{
    internal class Program
    {
        static async Task<int> Main(string[] args)
        {
            var rootCommand = new RootCommand("Insighta Labs+ CLI - Demographic Intelligence Platform");

            // Add commands
            rootCommand.AddCommand(LoginCommand.Create());
            rootCommand.AddCommand(LogoutCommand.Create());
            rootCommand.AddCommand(ProfilesCommand.Create());
            rootCommand.AddCommand(SearchCommand.Create());
            rootCommand.AddCommand(ExportCommand.Create());

            return await rootCommand.InvokeAsync(args);
        }
    }
}

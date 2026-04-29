# Insighta.CLI


Command-line tool for Insighta Labs+ demographic intelligence platform.

## Installation

# bash
dotnet tool install --global Insighta.CLI
#Commands
## Command           	Description
insighta login  |	Authenticate with GitHub

insighta profiles |  --gender male --country NG --limit 10	Query profiles with filters

insighta search | "young males from nigeria"	Natural language search

insighta export | --gender female --output results.csv	Export to CSV

insighta logout | 	Clear stored credentials

# Configuration
Credentials stored at ~/.insighta/credentials.json

Build from Source
bash
git clone https://github.com/Precious-Adeoye/Insighta.CLI

cd insighta-cli

dotnet build -c Release

dotnet pack -c Release

dotnet tool install --global --add-source ./bin/Release Insighta.CLI

# Environment Setup Guide

## Required Software

1. **.NET 8 SDK** – [Download](https://dotnet.microsoft.com/download/dotnet/8.0)
2. **IDE** – Visual Studio 2022 (17.8+) or VS Code with the official C# Dev Kit
3. **Git** – [Download](https://git-scm.com/downloads)
4. **Database** – SQLite (bundled with .NET provider) or SQL Server Express if your team standardises on it
5. **API Client** – Postman, Insomnia, or VS Code REST Client extension
6. **Video Recorder** – Loom, OBS, or Teams recording for the Week 21 demo

## Verification Checklist

```bash
# 1. Confirm .NET 8 installation
dotnet --version

# 2. Clone your fork
git clone https://github.com/YOUR-USERNAME/LearnAndCode-TaskFlow.git
cd LearnAndCode-TaskFlow

# 3. Restore packages
dotnet restore TaskFlowAPI.sln

# 4. Apply database migrations (creates taskflow.db in TaskFlowAPI/)
cd TaskFlowAPI
~/.dotnet/tools/dotnet-ef database update

# 5. Run the API
dotnet run

# 6. In another terminal run tests
cd ..
dotnet test TaskFlowAPI.sln
```

You should see Swagger running on `https://localhost:5001/swagger` and the test suite reporting two skipped placeholder tests (no failures).

## Troubleshooting

- **`dotnet` not found** – Ensure the SDK is installed and the terminal has been restarted after installation.
- **SQLite locking errors** – Close any DB browser windows and delete `TaskFlowAPI/taskflow.db` before re-running migrations.
- **`dotnet-ef` command missing** – Install the tool with `dotnet tool install --global dotnet-ef` and use `~/.dotnet/tools/dotnet-ef ...` the first time.
- **SSL certificate warnings** – Run `dotnet dev-certs https --trust` and restart your browser.

## Getting Help

1. Ask in the team chat with the full command and error output.
2. Join the next scheduled office hours.
3. If still blocked after 30 minutes, schedule a 1:1 with your mentor.

Do not remain blocked. Setup should take less than 30 minutes end-to-end.

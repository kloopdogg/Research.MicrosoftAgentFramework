# Research.MicrosoftAgentFramework

## How to build and run

Requires the [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0).

> **Known issue:** restore currently fails with `NU1605` (package downgrade). `AgentConsole.csproj` floats `Microsoft.Agents.AI*` to `*-*`, and the latest `Microsoft.Agents.AI.Workflows` needs `Microsoft.Extensions.AI >= 11.0.1`, while the project pins 9.9.1. Until the package versions are aligned, the commands below will not complete.

```bash
# Build
dotnet build MsAgentFramework.sln

# Configure Azure OpenAI (stored in user secrets, not in the repo)
dotnet user-secrets set "Agents:AzureOpenAI:Endpoint" "<endpoint>" --project AgentConsole
dotnet user-secrets set "Agents:AzureOpenAI:ApiKey" "<api-key>" --project AgentConsole
dotnet user-secrets set "Agents:AzureOpenAI:Deployment" "<deployment-name>" --project AgentConsole

# Run
dotnet run --project AgentConsole

# Test (there are no test projects yet, so this currently has nothing to run)
dotnet test MsAgentFramework.sln
```

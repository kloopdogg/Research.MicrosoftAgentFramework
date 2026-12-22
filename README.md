# Research.MicrosoftAgentFramework
## How to build and run

Requires the [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) and an Azure OpenAI deployment.

```bash
# Build
dotnet build MsAgentFramework.sln

# Configure Azure OpenAI settings (stored in user secrets, not in the repo)
dotnet user-secrets set "Agents:AzureOpenAI:Endpoint" "https://<your-resource>.openai.azure.com/" --project AgentConsole
dotnet user-secrets set "Agents:AzureOpenAI:ApiKey" "<your-key>" --project AgentConsole
dotnet user-secrets set "Agents:AzureOpenAI:Deployment" "<your-deployment-name>" --project AgentConsole

# Run
dotnet run --project AgentConsole

# Test
dotnet test MsAgentFramework.sln
```

Note: the solution currently contains no test projects, so `dotnet test` has nothing to run yet.

> **Known issue:** `dotnet build` (and therefore `dotnet run` and `dotnet test`) currently fails at restore with `NU1605` (package downgrade). `Microsoft.Agents.AI.Workflows` is referenced with a floating version (`*-*`) and now resolves to a release that needs `Microsoft.Extensions.AI` 11.0.1 or later, while `AgentConsole.csproj` pins 9.9.1. Until the package versions are aligned, the commands above will not complete.

# Research.MicrosoftAgentFramework

## Getting Started

Runs the `ReleaseBuddy` agent, which summarizes PRs, against an Azure OpenAI deployment.

**Prerequisites**

- .NET 9 SDK (project targets `net9.0`)
- Azure OpenAI resource with a chat model deployment

**Configure** (user-secrets, placeholder values):

```bash
cd AgentConsole
dotnet user-secrets set "Agents:AzureOpenAI:Endpoint" "https://<your-resource>.openai.azure.com/"
dotnet user-secrets set "Agents:AzureOpenAI:ApiKey" "<your-api-key>"
dotnet user-secrets set "Agents:AzureOpenAI:Deployment" "<your-deployment-name>"
cd ..
```

**Build and run**

```bash
dotnet restore
dotnet build
dotnet run --project AgentConsole
```

> **Known issue:** `dotnet restore` currently fails with `NU1605` (package downgrade).
> `Microsoft.Agents.AI.Workflows` 1.29.0 (resolved from the floating `*-*` reference) requires
> `Microsoft.Extensions.AI >= 11.0.1`, but `AgentConsole.csproj` pins `9.9.1`. Build and run will
> not succeed until the package versions are reconciled.

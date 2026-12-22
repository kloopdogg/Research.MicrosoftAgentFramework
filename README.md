# Research.MicrosoftAgentFramework

## Getting Started

**Prerequisites**

- .NET 9 SDK
- Azure OpenAI resource: endpoint, API key, model deployment name

**Configure** (read from user secrets only)

```sh
dotnet user-secrets set "Agents:AzureOpenAI:Endpoint" "<endpoint-url>" --project AgentConsole
dotnet user-secrets set "Agents:AzureOpenAI:ApiKey" "<api-key>" --project AgentConsole
dotnet user-secrets set "Agents:AzureOpenAI:Deployment" "<deployment-name>" --project AgentConsole
```

**Build**

```sh
dotnet build MsAgentFramework.sln
```

Known issue: `Microsoft.Agents.AI` and `Microsoft.Agents.AI.Workflows` use floating preview versions (`*-*`). Restore currently fails with NU1605 (`Microsoft.Agents.AI.Workflows` 1.29.0 requires `Microsoft.Extensions.AI` >= 11.0.1; the project pins 9.9.1).

**Run**

```sh
dotnet run --project AgentConsole
```

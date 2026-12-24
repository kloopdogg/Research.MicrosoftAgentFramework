# Research.MicrosoftAgentFramework

## How to run

**Prerequisites**

- [.NET SDK](https://dotnet.microsoft.com/download) 9.0 or newer (the project targets `net9.0`)
- An Azure OpenAI resource with a chat model deployment

**Configure**

From the repository root, store your settings in user-secrets (replace the placeholders):

```bash
dotnet user-secrets set "Agents:AzureOpenAI:Endpoint" "https://<resource>.openai.azure.com/" --project AgentConsole
dotnet user-secrets set "Agents:AzureOpenAI:ApiKey" "<api-key>" --project AgentConsole
dotnet user-secrets set "Agents:AzureOpenAI:Deployment" "<deployment-name>" --project AgentConsole
```

**Run**

```bash
dotnet run --project AgentConsole
```

The agent's summary is printed to the console.

> The project references prerelease Microsoft Agent Framework packages, so restore resolves preview versions from NuGet.

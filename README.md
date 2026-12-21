# Research.MicrosoftAgentFramework

## Health endpoints

No health endpoints are needed, and none are provided.

`AgentConsole` is a console app, not a long-running service. It creates one agent, makes a single `RunAsync` call, prints the response and exits. It does not listen for HTTP requests, so there is nothing for a load balancer, orchestrator or uptime probe to check. Whether a run succeeded is shown by its output and its process exit code.

If this project later becomes a hosted service (for example an ASP.NET Core API that serves the agent), add health checks then, using `AddHealthChecks()` and `MapHealthChecks("/health")`.

using Azure.AI.OpenAI;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Azure;
using Microsoft.Extensions.Configuration;

var config = new ConfigurationBuilder()
    .AddUserSecrets<Program>()
    .Build();

string endpoint = config["Agents:AzureOpenAI:Endpoint"]!;
string apiKey = config["Agents:AzureOpenAI:ApiKey"]!;
string deployment = config["Agents:AzureOpenAI:Deployment"]!;

AzureOpenAIClient client = new(new Uri(endpoint), new AzureKeyCredential(apiKey));

IChatClient chatClient = client
    .GetChatClient(deployment)
    .AsIChatClient();

var agent = new ChatClientAgent(
    chatClient,
    name: "ReleaseBuddy",
    instructions: "Summarize PRs and write release notes.",
    description: "An agent that summarizes PRs and writes release notes."
    );

var response = await agent.RunAsync("Summarize this PR in bullet points.");
Console.WriteLine(response);
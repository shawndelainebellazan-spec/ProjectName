using Microsoft.Agents.AI;
using Microsoft.Agents.AI.DevUI;
using Microsoft.Agents.AI.Hosting;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OllamaSharp;

namespace ProjectName.ServiceDefaults;

public static class AgentExtensions
{
    public static IHostApplicationBuilder AddSovereignAgent(
        this IHostApplicationBuilder builder,
        string agentName,
        string personaInstructions)
    {
        var connectionString = builder.Configuration.GetConnectionString("ollama") ?? "http://localhost:11434";
        var modelName = builder.Configuration["OLLAMA_MODEL_NAME"] ?? "llama3.2";

        // 1. Register the Brain (Ollama)
        IChatClient chatClient = new OllamaApiClient(new Uri(connectionString), modelName);

        // Register it as the default ChatClient
        builder.Services.AddChatClient(chatClient);

        // 2. Register OpenAI Protocol Handlers
        // This bridges Ollama to the OpenAI-format expected by DevUI
        builder.Services.AddOpenAIResponses();
        builder.Services.AddOpenAIConversations();

        // 3. Register the Sovereign Identity
        // We register the AIAgent as a Singleton so the UI and gRPC can both find it
        var agent = chatClient.AsAIAgent(name: agentName, instructions: personaInstructions);
        builder.Services.AddSingleton<AIAgent>(agent);

        // Register for internal MAF discovery
        builder.AddAIAgent(agentName, personaInstructions);

        // 4. Register visualizers
        builder.Services.AddDevUI();
        builder.AddOpenApiDocumentation(agentName, $"Sovereign Agent Service: {agentName}");

        return builder;
    }

    public static WebApplication UseSovereignAgentDefaults(this WebApplication app)
    {
        app.MapDefaultEndpoints();
        app.UseOpenApiDocumentation();

        // Map the required protocol endpoints
        app.MapOpenAIResponses();
        app.MapOpenAIConversations();

        if (app.Environment.IsDevelopment())
        {
            // Map the X-Ray vision
            app.MapDevUI();
        }

        return app;
    }
}
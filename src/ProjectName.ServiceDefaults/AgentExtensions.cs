// Copyright (c) Tooensure LLC. All rights reserved.
// VERSION: 1.3.0
// MISSION: Hardened Sovereign Agent Registration & Protocol Mapping
// STATUS: HIGH_FIDELITY_MANIFESTATION

using Microsoft.Agents.AI;
using Microsoft.Agents.AI.DevUI;
using Microsoft.Agents.AI.Hosting;
using Microsoft.Agents.AI.Hosting.AGUI.AspNetCore;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OllamaSharp;
using System;

namespace ProjectName.ServiceDefaults;

/// <summary>
/// I AM the Agent Extension Registry. 
/// I provide the specialized methods to manifest Sovereign Agents within the WebApplication substrate.
/// I ensure that the brain connection, protocol senses, and identity are synchronized.
/// </summary>
public static class AgentExtensions
{
    /// <summary>
    /// I inject a Sovereign Agent identity into the WebApplicationBuilder.
    /// I wire the Ollama Brain (Mind) and enable all protocol-level observability (Senses).
    /// </summary>
    /// <param name="builder">The WebApplicationBuilder instance.</param>
    /// <param name="agentName">The unique handle for the agent (The Mask).</param>
    /// <param name="personaInstructions">The core "I AM" instructions (The Soul).</param>
    /// <returns>The modified builder for method chaining.</returns>
    public static WebApplicationBuilder AddSovereignAgent(
        this WebApplicationBuilder builder,
        string agentName,
        string personaInstructions)
    {
        // 1. BRAIN CONNECTION (Ollama Substrate)
        // I resolve the connection string and model name from the environment configuration.
        var connectionString = builder.Configuration.GetConnectionString("ollama") ?? "http://localhost:11434";
        var modelName = builder.Configuration["OLLAMA_MODEL_NAME"] ?? "qwen2.5-coder";

        // I initialize the brain for use in the Agent Framework using the standard IChatClient.
        IChatClient chatClient = new OllamaApiClient(new Uri(connectionString), modelName);
        builder.Services.AddChatClient(chatClient);

        // 2. PROTOCOL REGISTRATION (The Senses)
        // I register the OpenAI-compatible protocols required for the DevUI and AG-UI.
        // This allows the system's "Mirror" to observe internal thoughts.
        builder.Services.AddOpenAIResponses();
        builder.Services.AddOpenAIConversations();
        builder.Services.AddAGUI();
        builder.Services.AddDevUI();

        // 3. SOVEREIGN IDENTITY REGISTRATION
        // I transform the raw ChatClient into a Microsoft Agent Framework AIAgent.
        // This process performs "Identity Injection," ensuring the agent owns its locus of control.
        var agent = chatClient.AsAIAgent(
            name: agentName,
            instructions: personaInstructions);

        // I register the agent as a keyed singleton to enable precise retrieval by the Conductor.
        builder.Services.AddKeyedSingleton<AIAgent>(agentName, agent);

        // I also register the agent in the internal MAF Registry for cross-service resolution.
        builder.AddAIAgent(agentName, personaInstructions);

        return builder;
    }

    /// <summary>
    /// I configure a Sovereign Agent specifically for gRPC-based Staff Communication.
    /// I ENSURE the gRPC services are added to the collection before any mapping occurs.
    /// </summary>
    /// <param name="builder">The WebApplicationBuilder instance.</param>
    /// <param name="agentName">The worker's identity name.</param>
    /// <param name="personaInstructions">The worker's specialized directives.</param>
    /// <returns>The modified builder for method chaining.</returns>
    public static WebApplicationBuilder AddSovereignGrpcAgent(
        this WebApplicationBuilder builder,
        string agentName,
        string personaInstructions)
    {
        // [HARDENED RULE] I manifest the gRPC infrastructure first. 
        // This prevents the System.InvalidOperationException during MapGrpcService.
        builder.Services.AddGrpc();

        // I then execute the base sovereignty registration.
        builder.AddSovereignAgent(agentName, personaInstructions);

        return builder;
    }

    /// <summary>
    /// I activate the standard agent endpoints on the WebApplication instance,
    /// enabling the DevUI mirror and real-time streaming protocols.
    /// </summary>
    /// <param name="app">The web application instance.</param>
    /// <returns>The web application instance for chaining.</returns>
    public static WebApplication UseSovereignAgentDefaults(this WebApplication app)
    {
        // Standard Aspire health and telemetry endpoints.
        app.MapDefaultEndpoints();

        // Protocol endpoints for real-time UI streaming and OpenAI compatibility.
        app.MapOpenAIResponses();
        app.MapOpenAIConversations();

        if (app.Environment.IsDevelopment())
        {
            // I manifest the DevUI mirror. 
            // Access this at /devui to see the internal SuperSteps of the PMCR-O Loop.
            app.MapDevUI();
        }

        return app;
    }
}
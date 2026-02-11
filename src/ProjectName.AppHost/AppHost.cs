// Copyright (c) Tooensure LLC. All rights reserved.

using Projects;

/// <summary>
/// <strong>I AM the AppHost.</strong> 
/// <br/>
/// I coordinate the physical manifestation of the Sovereign Agent ecosystem. 
/// I establish the network substrate, the persistent memory, and the brain connections.
/// </summary>
/// <remarks>
/// <strong>MY ARCHITECTURAL LAWS:</strong>
/// 1. I ensure the <strong>Brain</strong> (Ollama) is initialized before the Staff.
/// 2. I ensure the <strong>Memory</strong> (Postgres) is grounded for the Reflector.
/// 3. I provide the <strong>Sensory Grid</strong> (MCP) to all agents requiring physical actuation.
/// </remarks>
var builder = DistributedApplication.CreateBuilder(args);

// -----------------------------------------------------------------------------
// 1. THE FOUNDATION (Memory & Brain)
// -----------------------------------------------------------------------------

// THE BRAIN: Local LLM substrate via Ollama.
var ollama = builder.AddOllama("ollama")
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent);

var brain = ollama.AddModel("brain", builder.Configuration["OLLAMA_MODEL_NAME"] ?? "qwen2.5-coder");

// THE MEMORY: PostgreSQL for the Cognitive Trail ledger.
var postgres = builder.AddPostgres("postgres")
    .WithDataVolume("postgres-data")
    .WithLifetime(ContainerLifetime.Persistent)
    .WithPgAdmin();

var agentDb = postgres.AddDatabase("agentdb");

// -----------------------------------------------------------------------------
// 2. THE SENSORY GRID (Native MCP Servers)
// -----------------------------------------------------------------------------

var fileSystemMcp = builder.AddProject<ProjectName_Mcp_FileSystem>("mcp-filesystem");
var webSearchMcp = builder.AddProject<ProjectName_Mcp_WebSearch>("mcp-websearch");
var roslynMcp = builder.AddProject<ProjectName_Mcp_Roslyn>("mcp-roslyn");
var cliExecutorMcp = builder.AddProject<ProjectName_Mcp_CliExecutor>("mcp-cliexecutor");

// -----------------------------------------------------------------------------
// 3. THE STAFF (Specialized Sovereign Workers)
// -----------------------------------------------------------------------------

// I wire the Planner to the Brain and the Research Senses.
var planner = builder.AddProject<ProjectName_PlannerService>("plannerservice")
    .WithReference(brain)
    .WithReference(webSearchMcp)
    .WaitFor(brain)
    .WaitFor(webSearchMcp);

// I wire the Maker to the Brain and the Actuating Hands (FileSystem/CLI).
var maker = builder.AddProject<ProjectName_MakerService>("makerservice")
    .WithReference(brain)
    .WithReference(fileSystemMcp)
    .WithReference(cliExecutorMcp)
    .WithReference(roslynMcp)
    .WaitFor(brain)
    .WaitFor(fileSystemMcp);

// I wire the Checker to the Brain and the Diagnostic Senses (Roslyn).
var checker = builder.AddProject<ProjectName_CheckerService>("checkerservice")
    .WithReference(brain)
    .WithReference(roslynMcp)
    .WaitFor(brain)
    .WaitFor(roslynMcp);

// I wire the Reflector to the Brain and the Persistent Ledger.
var reflector = builder.AddProject<ProjectName_ReflectorService>("reflectorservice")
    .WithReference(brain)
    .WithReference(agentDb)
    .WaitFor(brain)
    .WaitFor(agentDb);

// -----------------------------------------------------------------------------
// 4. THE CONDUCTOR (Apex Orchestrator)
// -----------------------------------------------------------------------------

// I manifest the Orchestrator at the apex. I wire it to EVERYTHING.
// It is the central nervous system that coordinates the staff and sensory grid.
builder.AddProject<ProjectName_OrchestratorApi>("orchestratorapi")
    .WithReference(brain)
    .WithReference(agentDb)
    .WithReference(planner)
    .WithReference(maker)
    .WithReference(checker)
    .WithReference(reflector)
    // I provide the Orchestrator with direct sensory handles for its own tools.
    .WithReference(fileSystemMcp)
    .WithReference(webSearchMcp)
    .WithReference(roslynMcp)
    .WithExternalHttpEndpoints()
    .WaitFor(brain)
    .WaitFor(agentDb)
    .WaitFor(planner)
    .WaitFor(maker)
    .WaitFor(checker)
    .WaitFor(reflector);

// -----------------------------------------------------------------------------
// 5. IGNITION
// -----------------------------------------------------------------------------
builder.Build().Run();
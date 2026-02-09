var builder = DistributedApplication.CreateBuilder(args);

// Parameters can still override via environment variables
var ollamaModelParam = builder.AddParameter("ollama-model-name");
var postgresPassword = builder.AddParameter("postgres-password", secret: true);

// --- PERSISTENCE ---
var postgres = builder.AddPostgres("postgres", password: postgresPassword)
                      .WithDataVolume("postgres-data")
                      .WithLifetime(ContainerLifetime.Persistent);

var agentdb = postgres.AddDatabase("agentdb");

// --- OLLAMA ---
var ollama = builder.AddOllama("ollama")
                    .WithDataVolume()
                    .WithLifetime(ContainerLifetime.Persistent);

var ollamaModel = ollama.AddModel("brain", "qwen2.5-coder");

// --- SERVICES ---
// Each service reads from its own appsettings.json via ServiceDefaults
// BUT you can override with parameters from AppHost if needed
var planner = builder.AddProject<Projects.ProjectName_PlannerService>("plannerservice")
                     .WithReference(agentdb)
                     .WithReference(ollamaModel)
                     // Optional: Override the appsettings.json value with parameter
                     .WithEnvironment("Ollama__ModelName", ollamaModelParam)
                     .WaitFor(agentdb)
                     .WaitFor(ollamaModel);

// 1. Initialize the Hands
var fileSystemMcp = builder.AddProject<Projects.ProjectName_Mcp_FileSystem>("mcp-filesystem")
    .WithExternalHttpEndpoints();

// 2. Inject MCP Endpoint into the Maker
var maker = builder.AddProject<Projects.ProjectName_MakerService>("makerservice")
    .WithReference(agentdb)
    .WithReference(ollamaModel)
    .WithEnvironment("Mcp__FileSystem__Endpoint", fileSystemMcp.GetEndpoint("http"))
    .WaitFor(fileSystemMcp);

// Checker uses its own config (llama3.2) - no override
var checker = builder.AddProject<Projects.ProjectName_CheckerService>("checkerservice")
                     .WithReference(agentdb)
                     .WithReference(ollamaModel)
                     .WaitFor(agentdb)
                     .WaitFor(ollamaModel);

var reflector = builder.AddProject<Projects.ProjectName_ReflectorService>("reflectorservice")
                       .WithReference(agentdb)
                       .WithReference(ollamaModel)
                       .WithEnvironment("Ollama__ModelName", ollamaModelParam)
                       .WaitFor(agentdb)
                       .WaitFor(ollamaModel);

// --- ORCHESTRATOR ---
builder.AddProject<Projects.ProjectName_OrchestratorApi>("orchestratorapi")
       .WithReference(agentdb)
       .WithReference(planner)
       .WithReference(maker)
       .WithReference(checker)
       .WithReference(reflector)
       .WaitFor(agentdb)
       .WaitFor(planner)
       .WaitFor(maker)
       .WaitFor(checker)
       .WaitFor(reflector)
       .WithExternalHttpEndpoints();


builder.Build().Run();
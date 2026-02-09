using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace ProjectName.ServiceDefaults;

public static class AgentTelemetry
{
    private const string Version = "1.0.0";

    // Activity Source for distributed tracing
    public static readonly ActivitySource OrchestratorSource = new("PMCRO.Orchestrator", Version);

    public static Activity? StartAgentActivity(string agentName, string operation, string? trailId = null)
    {
        var activity = OrchestratorSource.StartActivity(operation);
        activity?.SetTag("agent.name", agentName);
        if (trailId != null) activity?.SetTag("cycle.id", trailId);
        return activity;
    }
}
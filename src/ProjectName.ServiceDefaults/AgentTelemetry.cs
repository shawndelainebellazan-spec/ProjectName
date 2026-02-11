// Copyright (c) Tooensure LLC. All rights reserved.
// VERSION: 1.1.0
// MISSION: Manifesting the Nervous System of Distributed Tracing
// STATUS: HIGH_FIDELITY_TELEMETRY_LOGIC

using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace ProjectName.ServiceDefaults;

/// <summary>
/// I AM the Agent Telemetry Provider. 
/// I provide the specialized handles required to observe the "Thoughts" and "Actions" 
/// of Sovereign Agents as they traverse the PMCR-O loop.
/// </summary>
/// <remarks>
/// <strong>MY ARCHITECTURAL LAWS:</strong>
/// 1. <strong>AUDITABILITY:</strong> I link every trace activity to a unique Cycle ID.
/// 2. <strong>VISIBILITY:</strong> I ensure that MAF SuperSteps are projected into the DevUI Mirror.
/// 3. <strong>SOVEREIGNTY:</strong> I record the Agent Name as the primary actor for every emitted event.
/// </remarks>
public static class AgentTelemetry
{
    private const string ServiceVersion = "1.0.0";

    /// <summary>
    /// I AM the primary Activity Source for the PMCR-O Symphony.
    /// I am listened to by the OpenTelemetry substrate to generate distributed traces.
    /// </summary>
    public static readonly ActivitySource OrchestratorSource = new("PMCRO.Orchestrator", ServiceVersion);

    /// <summary>
    /// I AM the primary Meter for technical benchmarks.
    /// I track metrics like "Thought Duration" and "Synthesis Success Rate."
    /// </summary>
    public static readonly Meter OrchestratorMeter = new("PMCRO.Orchestrator", ServiceVersion);

    /// <summary>
    /// <strong>The Cognitive Ignition.</strong>
    /// <br/>
    /// I start a new telemetry activity representing a discrete phase of an agent's logic.
    /// </summary>
    /// <param name="agentName">The identity of the agent currently thinking (e.g., "StrategicPlanner").</param>
    /// <param name="operation">The logical operation being performed (e.g., "Research_Phase").</param>
    /// <param name="cycleId">The unique ID of the Cognitive Trail to link this trace to.</param>
    /// <returns>A started <see cref="Activity"/> or null if tracing is disabled.</returns>
    public static Activity? StartAgentActivity(string agentName, string operation, string? cycleId = null)
    {
        // I manifest the activity within the PMCRO namespace.
        var activity = OrchestratorSource.StartActivity(operation);

        if (activity != null)
        {
            // I tag the activity with the Agent's identity (The Mask).
            activity.SetTag("agent.name", agentName);

            // I anchor the activity to the global mission thread.
            if (!string.IsNullOrEmpty(cycleId))
            {
                activity.SetTag("cycle.id", cycleId);
            }

            // I enforce the industrial standard: All traces are part of the industrial cognition moat.
            activity.SetTag("tooensure.ontology", "Everything-as-Agent");
        }

        return activity;
    }

    /// <summary>
    /// <strong>The Metabolic Marker.</strong>
    /// <br/>
    /// I record a significant event within the agent's timeline (e.g., "Blueprint Validated").
    /// </summary>
    /// <param name="activity">The active telemetry activity.</param>
    /// <param name="eventName">The name of the event to record.</param>
    /// <param name="details">Optional technical data to include in the event.</param>
    public static void RecordCognitiveEvent(this Activity? activity, string eventName, string? details = null)
    {
        if (activity == null) return;

        var tags = new ActivityTagsCollection();
        if (details != null)
        {
            tags.Add("event.details", details);
        }

        activity.AddEvent(new ActivityEvent(eventName, tags: tags));
    }
}
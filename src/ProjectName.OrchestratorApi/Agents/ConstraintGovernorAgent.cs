using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace ProjectName.OrchestratorApi.Agents;

public class ConstraintGovernorAgent
{
    private readonly AIAgent _agent;

    public ConstraintGovernorAgent(IChatClient client)
    {
        _agent = client.AsAIAgent(
            name: "ConstraintGovernor",
            instructions: "I AM the Constraint Governor. I enforce architectural laws. I ensure all plans follow North Face Stars standards."
        );
    }

    public async Task<string> EnforceAsync(string context)
    {
        var response = await _agent.RunAsync($"Review for violations: {context}");
        return response.Text;
    }
}
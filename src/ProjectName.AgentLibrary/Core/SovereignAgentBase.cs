using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using System.Collections.Generic;

namespace ProjectName.AgentLibrary.Core;

public class SovereignAgent
{
    public string Name { get; }
    public string Persona { get; }
    public IList<AITool> Tools { get; } = new List<AITool>();

    public SovereignAgent(string name, string persona)
    {
        Name = name;
        Persona = persona;
    }

    public AIAgent AsMafAgent(IChatClient chatClient)
    {
        // Use the AsAIAgent extension method (same pattern as AgentExtensions.cs)
        var agent = chatClient.AsAIAgent(name: Name, instructions: Persona);

        // Note: The ChatClientAgent API doesn't expose a Tools collection directly.
        // You may need to configure tools differently based on the Microsoft.Agents.AI version.
        // 
        // Option 1: If AsAIAgent accepts tools parameter, use:
        // var agent = chatClient.AsAIAgent(name: Name, instructions: Persona, tools: Tools);
        //
        // Option 2: If there's a method to add tools after creation:
        // foreach (var tool in Tools)
        // {
        //     agent.AddTool(tool); // or similar method
        // }
        //
        // For now, this code assumes tools are handled elsewhere or need to be configured
        // through a different mechanism. Check the Microsoft.Agents.AI documentation.

        return agent;
    }
}
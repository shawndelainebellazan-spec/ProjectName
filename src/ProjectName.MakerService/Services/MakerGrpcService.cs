// ==============================================================================
// FILE: MakerGrpcService.cs
// PURPOSE: Maker Agent gRPC Service - Executes plans using MCP tools
// COPYRIGHT: Tooensure LLC - Proprietary and Confidential
// ==============================================================================
using Grpc.Core;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using ProjectName.Contracts;
using System.Linq;
using System.Text.Json;

namespace ProjectName.MakerService.Services
{
    /// <summary>
    /// I AM the Maker Service. I receive plans and execute them using available MCP Tools.
    /// </summary>
    public class MakerGrpcService : MakerAgent.MakerAgentBase
    {
        private readonly AIAgent _agent;
        private readonly IEnumerable<AITool> _tools;
        private readonly ILogger<MakerGrpcService> _logger;

        public MakerGrpcService(
            IChatClient chatClient,
            IEnumerable<AITool> tools,
            ILogger<MakerGrpcService> logger)
        {
            _logger = logger;
            _tools = tools;

            // Create the Maker AIAgent with tools (convert IEnumerable to IList)
            _agent = chatClient.AsAIAgent(
                name: "MakerAgent",
                instructions: "You are the Maker Agent. Execute plans using available MCP tools.",
                tools: tools?.ToList());
        }

        /// <summary>
        /// Executes a plan by using available MCP tools to create artifacts.
        /// </summary>
        public override async Task<MakerResponse> ExecuteTask(
            MakerRequest request,
            ServerCallContext context)
        {
            try
            {
                _logger.LogInformation("I AM the Maker. Executing plan...");

                var planJson = request.PlanJson;
                var executionPrompt = BuildExecutionPrompt(planJson);

                _logger.LogInformation("Available tools: {ToolCount}", _tools?.Count() ?? 0);
                if (_tools != null)
                {
                    foreach (var tool in _tools)
                    {
                        _logger.LogInformation("  - {ToolName}", tool.Name);
                    }
                }

                // Execute the plan using the AIAgent
                var response = await _agent.RunAsync(executionPrompt);

                var resultText = response.Text ?? string.Empty;
                _logger.LogInformation("I have completed execution. Result length: {Length}", resultText.Length);

                // Process the result
                var artifactData = BuildArtifactResponse(response);

                return new MakerResponse
                {
                    ArtifactData = artifactData
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "I encountered an error during execution.");
                throw new RpcException(
                    new Status(StatusCode.Internal, $"Execution failed: {ex.Message}"));
            }
        }

        /// <summary>
        /// Builds the execution prompt for the LLM.
        /// </summary>
        private string BuildExecutionPrompt(string planJson)
        {
            return $@"I AM the Maker Agent. I execute plans by using the available MCP tools.

PLAN TO EXECUTE:
{planJson}

INSTRUCTIONS:
- Read and understand the plan carefully
- Use the available MCP tools (WriteFile, ReadFile, CreateDirectory, etc.) to execute each step
- Create all necessary files and directories as specified in the plan
- Ensure each step is completed before moving to the next
- Report any issues or blockers encountered

Execute this plan now and provide the results.";
        }

        /// <summary>
        /// Builds the artifact response from the execution result.
        /// </summary>
        private string BuildArtifactResponse(AgentResponse agentResponse)
        {
            if (agentResponse == null)
            {
                return JsonSerializer.Serialize(new { Status = "FAILED", Error = "No response received" });
            }

            var response = new
            {
                Status = "COMPLETED",
                Content = agentResponse.Text ?? "",

                // Extract tool calls if available from messages
                ToolCalls = agentResponse.Messages?
                    .SelectMany(m => m.Contents)
                    .OfType<FunctionCallContent>()
                    .Select(fc => new
                    {
                        ToolName = fc.Name,
                        Arguments = fc.Arguments,
                        CallId = fc.CallId
                    }).ToList(),

                // Extract tool results if available from messages
                ToolResults = agentResponse.Messages?
                    .SelectMany(m => m.Contents)
                    .OfType<FunctionResultContent>()
                    .Select(fr => new
                    {
                        CallId = fr.CallId,
                        Result = fr.Result?.ToString() ?? ""
                    }).ToList(),

                CompletedAt = DateTimeOffset.UtcNow
            };

            return JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                WriteIndented = true
            });
        }
    }
}
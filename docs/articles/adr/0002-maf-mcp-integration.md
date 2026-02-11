# 2. MAF + MCP Hybrid Bridge

Date: 2026-02-10

## Status
Accepted

## Context
The **Microsoft Agent Framework (MAF)** is a .NET-native orchestration engine. The **Model Context Protocol (MCP)** is an open standard for tool exposure. We needed to combine them.

## Decision
We implemented a **McpBridgeService** in the Orchestrator.
1.  MCP Servers run as standalone Aspire projects (`mcp-filesystem`, etc.).
2.  The Orchestrator uses `HostedMcpServerTool` (from MAF) to connect to them via HTTP/SSE.
3.  The MAF `FunctionInvokingChatClient` handles the JSON-RPC negotiation seamlessly.

## Consequences
*   **Pros:** We can use ANY standard MCP server (even Python/Node ones) with our .NET Agents.
*   **Cons:** Requires `HostedMcpServerTool` which is currently Experimental (`MEAI001`). We accepted this risk.
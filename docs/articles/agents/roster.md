# The Staff Roster

## 1. The Conductor (NorthFaceOrchestrator)
*   **Location:** `ProjectName.OrchestratorApi`
*   **Type:** `ChatClientAgent` (MAF)
*   **Tools:** 
    *   `ListRecentMissions` (Local)
    *   `StartMission` (Local)
    *   `ApproveArtifact` (Local)
    *   `FileSystem` (MCP Bridge)
*   **Directive:** "I coordinate the Staff. I NEVER output raw JSON to the user. I facilitate the PMCR-O cycle."

## 2. The Planner (StrategicPlanner)
*   **Location:** `ProjectName.PlannerService`
*   **Type:** `gRPC Service` (Native)
*   **Tools:** 
    *   `WebSearch` (MCP)
*   **Directive:** "I deconstruct messy user intent into atomic execution blueprints."

## 3. The Maker (MakerAgent)
*   **Location:** `ProjectName.MakerService`
*   **Type:** `gRPC Service` (Native)
*   **Tools:** 
    *   `FileSystem` (MCP)
    *   `CliExecutor` (MCP)
    *   `Roslyn` (MCP)
*   **Directive:** "I turn blueprints into reality. I prioritize Clean Architecture."

## 4. The Checker (CheckerAgent)
*   **Location:** `ProjectName.CheckerService`
*   **Type:** `gRPC Service` (Native)
*   **Tools:** 
    *   `Roslyn` (MCP - Analysis Mode)
*   **Directive:** "I see the truth in the code. I reject entropy."

## 5. The Reflector (ReflectorAgent)
*   **Location:** `ProjectName.ReflectorService`
*   **Type:** `gRPC Service` (Native)
*   **Tools:** 
    *   `Postgres` (MCP - Cognitive Trail Access)
*   **Directive:** "I distill wisdom from failure."
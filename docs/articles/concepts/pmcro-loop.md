# The PMCR-O Loop: Industrialized Cognition

The system does not run linearly; it runs in a **Strange Loop** called **PMCR-O**.

## P - Plan
**Agent:** `StrategicPlanner`  
**Input:** Raw Seed Intent ("Build a CRM")  
**Output:** `StrategicPlan` (JSON)  
**Mechanism:** 
The Planner refuses to write code. It only constructs the *architecture*. It utilizes `WebSearch` to ground its plans in current documentation.

## M - Make
**Agent:** `MakerAgent`  
**Input:** `StrategicPlan`  
**Output:** Physical Artifacts (C# Files)  
**Mechanism:** 
The Maker utilizes the `FileSystem` and `CliExecutor` MCP tools. It does not "hallucinate" code; it writes files to disk and runs `dotnet build` to verify them.

## C - Check
**Agent:** `CheckerAgent`  
**Input:** Physical Artifacts  
**Output:** `ValidationVerdict` (Pass/Fail)  
**Mechanism:** 
The Checker uses `Roslyn` analysis to inspect the Maker's work. It looks for "Spaghetti Code" and violations of the "North Face Stars" standard.

## R - Reflect
**Agent:** `ReflectorAgent`  
**Input:** `ValidationVerdict` + `CognitiveTrail`  
**Output:** `ReflectionReport` (Wisdom)  
**Mechanism:** 
If the Check fails, the Reflector analyzes *why*. It updates the Global Constraints to prevent the Maker from repeating the error. This is **Learning**.

## O - Observe (The Conductor)
**Agent:** `NorthFaceOrchestrator`  
**Role:** 
The Conductor holds the context. It decides when to loop back to Plan (Pivot) or Make (Iterate). It manages the **SuperSteps** in the MAF Workflow.

```mermaid
graph TD
    User((Source)) -->|Seed Intent| Orch{Orchestrator}
    Orch -->|Delegates| Plan[Planner]
    Plan -->|Blueprint| Make[Maker]
    Make -->|Artifacts| Check[Checker]
    Check -->|Verdict| Ref[Reflector]
    Ref -->|Insights| Orch
    Orch -->|Approval| User
// Copyright (c) Tooensure LLC. All rights reserved.

namespace ProjectName.Domain.ValueObjects;

/// <summary>
/// I AM the Approval Request. I contain the data the Human needs to see to make a decision.
/// </summary>
/// <param name="Artifact">The code or text produced by the Maker.</param>
/// <param name="Verdict">The technical audit report from the Checker.</param>
public record ApprovalRequest(string Artifact, string Verdict);

/// <summary>
/// I AM the Approval Response. I contain the Human's decision and optional feedback.
/// </summary>
/// <param name="IsApproved">True if the artifact is accepted.</param>
/// <param name="Feedback">Optional instructions for the next iteration if rejected.</param>
public record ApprovalResponse(bool IsApproved, string? Feedback);
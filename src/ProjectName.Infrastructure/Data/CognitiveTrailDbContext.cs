using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectName.Domain.ValueObjects;

namespace ProjectName.Infrastructure.Data;

/// <summary>
/// I AM the Cognitive Trail Database Context.
/// I persist every cycle, iteration, and decision across all agents.
/// </summary>
public class CognitiveTrailDbContext : DbContext
{
    public CognitiveTrailDbContext(DbContextOptions<CognitiveTrailDbContext> options) : base(options)
    {
    }

    // Cognitive Trail Tables
    public DbSet<CognitiveTrail> CognitiveTrails { get; set; } = null!;
    public DbSet<Cycle> Cycles { get; set; } = null!;
    public DbSet<AgentExecution> AgentExecutions { get; set; } = null!;
    public DbSet<ValidationResult> ValidationResults { get; set; } = null!;
    public DbSet<ReflectionAnalysis> Reflections { get; set; } = null!;
    public DbSet<LearnedConstraint> Constraints { get; set; } = null!;
    public DbSet<SuccessPattern> Patterns { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // CognitiveTrail Configuration
        modelBuilder.Entity<CognitiveTrail>(entity =>
        {
            entity.ToTable("cognitive_trails");
            entity.HasKey(e => e.TrailId);

            entity.Property(e => e.TrailId)
                .HasColumnName("trail_id")
                .ValueGeneratedOnAdd();

            entity.Property(e => e.SessionId)
                .HasColumnName("session_id")
                .IsRequired();

            entity.Property(e => e.InitialIntent)
                .HasColumnName("initial_intent")
                .IsRequired()
                .HasMaxLength(2000);

            entity.Property(e => e.StartedAt)
                .HasColumnName("started_at")
                .IsRequired();

            entity.Property(e => e.CompletedAt)
                .HasColumnName("completed_at");

            entity.Property(e => e.Status)
                .HasColumnName("status")
                .IsRequired()
                .HasMaxLength(50);

            // Relationships
            entity.HasMany(e => e.Cycles)
                  .WithOne()
                  .HasForeignKey("TrailId")
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Cycle Configuration
        modelBuilder.Entity<Cycle>(entity =>
        {
            entity.ToTable("cycles");
            entity.HasKey(e => e.CycleId);

            entity.Property(e => e.CycleId)
                .HasColumnName("cycle_id")
                .ValueGeneratedOnAdd();

            entity.Property<Guid>("TrailId")
                .HasColumnName("trail_id")
                .IsRequired();

            entity.Property(e => e.CycleNumber)
                .HasColumnName("cycle_number")
                .IsRequired();

            entity.Property(e => e.Goal)
                .HasColumnName("goal")
                .IsRequired()
                .HasMaxLength(2000);

            entity.Property(e => e.StartedAt)
                .HasColumnName("started_at")
                .IsRequired();

            entity.Property(e => e.CompletedAt)
                .HasColumnName("completed_at");

            entity.Property(e => e.FinalStatus)
                .HasColumnName("final_status")
                .HasMaxLength(50);

            entity.Property(e => e.IterationCount)
                .HasColumnName("iteration_count")
                .HasDefaultValue(0);

            // Relationships
            entity.HasMany(e => e.AgentExecutions)
                  .WithOne()
                  .HasForeignKey("CycleId")
                  .OnDelete(DeleteBehavior.Cascade);

            // Index for querying
            entity.HasIndex("TrailId");
        });

        // AgentExecution Configuration
        modelBuilder.Entity<AgentExecution>(entity =>
        {
            entity.ToTable("agent_executions");
            entity.HasKey(e => e.ExecutionId);

            entity.Property(e => e.ExecutionId)
                .HasColumnName("execution_id")
                .ValueGeneratedOnAdd();

            entity.Property<Guid>("CycleId")
                .HasColumnName("cycle_id")
                .IsRequired();

            entity.Property(e => e.AgentName)
                .HasColumnName("agent_name")
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.AgentRole)
                .HasColumnName("agent_role")
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.Phase)
                .HasColumnName("phase")
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.StartedAt)
                .HasColumnName("started_at")
                .IsRequired();

            entity.Property(e => e.CompletedAt)
                .HasColumnName("completed_at");

            entity.Property(e => e.InputData)
                .HasColumnName("input_data")
                .HasColumnType("jsonb");

            entity.Property(e => e.OutputData)
                .HasColumnName("output_data")
                .HasColumnType("jsonb");

            entity.Property(e => e.TraceId)
                .HasColumnName("trace_id")
                .HasMaxLength(100);

            entity.Property(e => e.TokensUsed)
                .HasColumnName("tokens_used");

            entity.Property(e => e.DurationMs)
                .HasColumnName("duration_ms");

            // Index for performance
            entity.HasIndex("CycleId");
            entity.HasIndex(e => e.TraceId);
        });

        // ValidationResult Configuration
        modelBuilder.Entity<ValidationResult>(entity =>
        {
            entity.ToTable("validation_results");
            entity.HasKey(e => e.ValidationId);

            entity.Property(e => e.ValidationId)
                .HasColumnName("validation_id")
                .ValueGeneratedOnAdd();

            entity.Property<Guid>("ExecutionId")
                .HasColumnName("execution_id")
                .IsRequired();

            entity.Property(e => e.Passed)
                .HasColumnName("passed")
                .IsRequired();

            entity.Property(e => e.Confidence)
                .HasColumnName("confidence");

            entity.Property(e => e.IssuesJson)
                .HasColumnName("issues")
                .HasColumnType("jsonb");

            entity.Property(e => e.PassedCriteriaJson)
                .HasColumnName("passed_criteria")
                .HasColumnType("jsonb");

            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired();

            // One-to-One relationship
            entity.HasIndex("ExecutionId").IsUnique();
        });

        // ReflectionAnalysis Configuration
        modelBuilder.Entity<ReflectionAnalysis>(entity =>
        {
            entity.ToTable("reflections");
            entity.HasKey(e => e.ReflectionId);

            entity.Property(e => e.ReflectionId)
                .HasColumnName("reflection_id")
                .ValueGeneratedOnAdd();

            entity.Property<Guid>("ExecutionId")
                .HasColumnName("execution_id")
                .IsRequired();

            entity.Property(e => e.RootCause)
                .HasColumnName("root_cause")
                .IsRequired()
                .HasMaxLength(2000);

            entity.Property(e => e.LearningJson)
                .HasColumnName("learning")
                .HasColumnType("jsonb");

            entity.Property(e => e.Decision)
                .HasColumnName("decision")
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.Confidence)
                .HasColumnName("confidence");

            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired();

            // Relationships
            entity.HasMany(e => e.EnhancedConstraints)
                  .WithOne()
                  .HasForeignKey("ReflectionId")
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex("ExecutionId").IsUnique();
        });

        // LearnedConstraint Configuration
        modelBuilder.Entity<LearnedConstraint>(entity =>
        {
            entity.ToTable("constraints");
            entity.HasKey(e => e.ConstraintId);

            entity.Property(e => e.ConstraintId)
                .HasColumnName("constraint_id")
                .ValueGeneratedOnAdd();

            entity.Property<Guid?>("ReflectionId")
                .HasColumnName("reflection_id");

            entity.Property(e => e.ConstraintText)
                .HasColumnName("constraint_text")
                .IsRequired()
                .HasMaxLength(2000);

            entity.Property(e => e.Source)
                .HasColumnName("source")
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.Priority)
                .HasColumnName("priority")
                .IsRequired()
                .HasMaxLength(20)
                .HasDefaultValue("MEDIUM");

            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired();

            entity.HasIndex("ReflectionId");
        });

        // SuccessPattern Configuration
        modelBuilder.Entity<SuccessPattern>(entity =>
        {
            entity.ToTable("patterns");
            entity.HasKey(e => e.PatternId);

            entity.Property(e => e.PatternId)
                .HasColumnName("pattern_id")
                .ValueGeneratedOnAdd();

            entity.Property(e => e.PatternName)
                .HasColumnName("pattern_name")
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.PatternType)
                .HasColumnName("pattern_type")
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.Description)
                .HasColumnName("description")
                .IsRequired()
                .HasMaxLength(2000);

            entity.Property(e => e.SuccessCount)
                .HasColumnName("success_count")
                .HasDefaultValue(0);

            entity.Property(e => e.FailureCount)
                .HasColumnName("failure_count")
                .HasDefaultValue(0);

            entity.Property(e => e.ConfidenceScore)
                .HasColumnName("confidence_score");

            entity.Property(e => e.TemplateJson)
                .HasColumnName("template")
                .HasColumnType("jsonb");

            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired();

            entity.Property(e => e.UpdatedAt)
                .HasColumnName("updated_at");

            // Indices for pattern lookup
            entity.HasIndex(e => e.PatternType);
            entity.HasIndex(e => e.PatternName);
        });
    }
}
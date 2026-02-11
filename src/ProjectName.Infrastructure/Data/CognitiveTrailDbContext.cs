// Copyright (c) Tooensure LLC. All rights reserved.

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using ProjectName.Domain.Entities;
using ProjectName.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace ProjectName.Infrastructure.Data;

/// <summary>
/// <strong>I AM the Cognitive Trail Database Context.</strong> 
/// <br/>
/// I govern the persistence of thoughts, agent identities, and their evolutionary history.
/// </summary>
/// <remarks>
/// <para>
/// <strong>MY MISSION:</strong>
/// I act as the physical "Substrate" for the system's memory. I map the fluid, high-dimensional 
/// <strong>JSONB</strong> data from the Brain (Ollama) into the rigid structure of the Ledger.
/// </para>
/// <para>
/// <strong>INTEGRATION:</strong>
/// I utilize EF Core Value Converters to transform complex Value Objects (Records) into 
/// queryable PostgreSQL JSONB columns, satisfying the Law of the Cognitive Trail.
/// </para>
/// </remarks>
public class CognitiveTrailDbContext : DbContext
{
    public CognitiveTrailDbContext(DbContextOptions<CognitiveTrailDbContext> options) : base(options) { }

    /// <summary>I AM the collection of Sovereign Agent identities.</summary>
    public DbSet<Agent> Agents => Set<Agent>();

    /// <summary>I AM the collection of historical Cognitive Trails.</summary>
    public DbSet<CognitiveTrail> Trails => Set<CognitiveTrail>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Standardized JSON serialization options to support the new Ollama Structured Output format
        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = false // Optimized for DB storage
        };

        // -----------------------------------------------------------------------------
        // 1. CONFIGURING THE AGENT ENTITY
        // -----------------------------------------------------------------------------
        modelBuilder.Entity<Agent>(entity =>
        {
            entity.HasIndex(e => e.Name).IsUnique();

            // I transform the AgentManifest into a JSONB column.
            // This allows the Agent's "Soul" to change its personality without a schema migration.
            entity.Property(e => e.Manifest)
                  .HasColumnType("jsonb")
                  .HasConversion(
                      v => JsonSerializer.Serialize(v, jsonOptions),
                      v => JsonSerializer.Deserialize<AgentManifest>(v, jsonOptions) ?? new AgentManifest()
                  );
        });

        // -----------------------------------------------------------------------------
        // 2. CONFIGURING THE COGNITIVE TRAIL ENTITY
        // -----------------------------------------------------------------------------
        modelBuilder.Entity<CognitiveTrail>(entity =>
        {
            entity.HasKey(e => e.Id);

            // I transform the chronological list of CycleRecords into a JSONB array.
            // VALUE COMPARER: I ensure EF Core detects changes when a new "Thought" is added to the list.
            var cyclesComparer = new ValueComparer<List<CycleRecord>>(
                (c1, c2) => c1 != null && c2 != null && c1.SequenceEqual(c2),
                c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
                c => c.ToList());

            entity.Property(e => e.Cycles)
                  .HasColumnType("jsonb")
                  .HasConversion(
                      v => JsonSerializer.Serialize(v, jsonOptions),
                      v => JsonSerializer.Deserialize<List<CycleRecord>>(v, jsonOptions) ?? new List<CycleRecord>()
                  )
                  .Metadata.SetValueComparer(cyclesComparer);
        });
    }

    /// <summary>
    /// I ensure all entities inheriting from BaseEntity update their 'UpdatedAt' timestamp.
    /// </summary>
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var entries = ChangeTracker
            .Entries()
            .Where(e => e.Entity is Domain.Common.BaseEntity && (e.State == EntityState.Added || e.State == EntityState.Modified));

        foreach (var entityEntry in entries)
        {
            ((Domain.Common.BaseEntity)entityEntry.Entity).UpdatedAt = DateTime.UtcNow;

            if (entityEntry.State == EntityState.Added)
            {
                ((Domain.Common.BaseEntity)entityEntry.Entity).CreatedAt = DateTime.UtcNow;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
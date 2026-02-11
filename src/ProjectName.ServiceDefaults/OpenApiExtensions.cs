// Copyright (c) Tooensure LLC. All rights reserved.
// VERSION: 1.1.0
// MISSION: Manifesting the Sovereign Documentation Gateway
// STATUS: HIGH_FIDELITY_OPENAPI_CONFIGURATION

using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.Annotations;
using System;
using System.IO;
using System.Reflection;

namespace ProjectName.ServiceDefaults;

/// <summary>
/// I AM the OpenApi Extension Registry. 
/// I provide the specialized logic to manifest technical documentation for Sovereign Agents.
/// </summary>
/// <remarks>
/// <strong>MY ARCHITECTURAL LAWS:</strong>
/// 1. <strong>ROOT DOMINANCE:</strong> I manifest the Swagger UI at the root path (/) for immediate human access.
/// 2. <strong>SCHEMA FIDELITY:</strong> I enable Annotations to ensure the Brain's structured outputs are accurately mapped.
/// 3. <strong>SOVEREIGN PERSONA:</strong> I ingest XML comments to preserve the "I AM" intent in the documentation.
/// </remarks>
public static class OpenApiExtensions
{
    /// <summary>
    /// I configure the Swagger generation engine.
    /// I enable support for Annotations and XML documentation.
    /// </summary>
    /// <param name="builder">The host application builder.</param>
    /// <param name="apiTitle">The title for the Sovereign Agent API.</param>
    /// <param name="apiDescription">The high-level mission description.</param>
    /// <returns>The modified builder for method chaining.</returns>
    public static IHostApplicationBuilder AddOpenApiDocumentation(
        this IHostApplicationBuilder builder,
        string apiTitle = "Sovereign Agent API",
        string apiDescription = "PMCR-O Industrialized Cognition Interface")
    {
        // I register the endpoint explorer required for API discovery.
        builder.Services.AddEndpointsApiExplorer();

        builder.Services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = apiTitle,
                Version = "v1",
                Description = apiDescription,
                Contact = new OpenApiContact
                {
                    Name = "Tooensure LLC - Meta-Agent Conductor",
                    Url = new Uri("https://tooensure.com")
                }
            });

            // [SOVEREIGN MOVE] I enable Annotations support.
            // This ensures that [SwaggerOperation] and [SwaggerResponse] are processed,
            // allowing us to define the "Soul" of each endpoint without naming prefixes.
            options.EnableAnnotations();

            // I attempt to siphon the XML documentation file from the assembly path.
            // This preserves the internal documentation comments in the external UI.
            var xmlFile = $"{Assembly.GetEntryAssembly()?.GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

            if (File.Exists(xmlPath))
            {
                options.IncludeXmlComments(xmlPath);
            }

            // I ensure Schema IDs are generated using the full type names to prevent
            // collisions in complex recursive agent models.
            options.CustomSchemaIds(type => type.FullName);
        });

        return builder;
    }

    /// <summary>
    /// I manifest the interactive documentation UI in the application substrate.
    /// </summary>
    /// <param name="app">The web application instance.</param>
    /// <returns>The web application instance for chaining.</returns>
    public static WebApplication UseOpenApiDocumentation(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                // [Hardened Constraint] I set the RoutePrefix to empty string.
                // This makes the documentation available at http://localhost:<port>/
                // rather than /swagger, satisfying the "Prefix Empty" requirement.
                options.RoutePrefix = string.Empty;

                options.SwaggerEndpoint("/swagger/v1/swagger.json", "Sovereign Agent API v1");

                // I enable deep linking to individual agent actions.
                options.EnableDeepLinking();

                // I disable the search box prefix to keep the UI clean.
                options.DisplayOperationId();
            });
        }

        return app;
    }
}
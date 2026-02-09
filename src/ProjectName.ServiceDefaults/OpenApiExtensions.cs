using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi;
using System.Reflection;

namespace ProjectName.ServiceDefaults;

public static class OpenApiExtensions
{
    /// <summary>
    /// Registers Swagger/OpenAPI generation with support for XML comments and Annotations.
    /// </summary>
    public static IHostApplicationBuilder AddOpenApiDocumentation(this IHostApplicationBuilder builder, string apiTitle, string apiDescription)
    {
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
                    Name = "PMCR-O Sovereign Agent System",
                    Url = new Uri("https://github.com/YourOrg/PMCRO")
                }
            });

            // 1. Enable [SwaggerOperation] attributes
            options.EnableAnnotations();

            // 2. Include XML Comments (The "Heavy Documentation")
            // This looks for a file named "ProjectName.AgentName.xml" in the build output
            var xmlFile = $"{Assembly.GetEntryAssembly()?.GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

            if (File.Exists(xmlPath))
            {
                options.IncludeXmlComments(xmlPath);
            }
        });

        return builder;
    }

    /// <summary>
    /// Enables the Swagger UI middleware.
    /// </summary>
    public static WebApplication UseOpenApiDocumentation(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
                c.RoutePrefix = string.Empty; // Serve Swagger at the root (http://localhost:port/)
                c.DocumentTitle = "PMCR-O Agent Interface";
            });
        }
        return app;
    }
}
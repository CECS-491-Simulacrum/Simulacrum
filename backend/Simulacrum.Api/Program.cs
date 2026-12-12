/** References:
 *
 * ASP.NET Core startup process:
 * https://learn.microsoft.com/en-us/aspnet/core/fundamentals/startup?view=aspnetcore-10.0
 *
 * Microsoft OpenAPI library & Swagger UI documentation:
 * https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/using-openapi-documents?view=aspnetcore-10.0
 *
 * Supabase client setup (DB connection upon initialization):
 * https://supabase.com/blog/getting-started-with-the-supabase-dotnet-sdk
 *
 * DbContext configuration and DI:
 * https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/
 */

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi;

using Simulacrum.Application;
using Simulacrum.Infrastructure;

using System.Text.Json.Nodes;
using Simulacrum.Core.Application;
using Simulacrum.Core.Application.DTOs;

DotNetEnv.Env.Load(); // Loading variables from .env

// 1. Configure app settings & register services for dependency injection.
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi(options =>
{
    // DEBUG: Adds an "Authorize" button to the Swagger UI 
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        // Checks if each component exists, and creates them if not
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT"
        };
        document.Security ??= [];
        document.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
        return Task.CompletedTask;
    });

    // Modifying default Swagger request body for POST and PATCH
    options.AddSchemaTransformer((schema, context, cancellationToken) =>
    { 
        if (context.JsonTypeInfo.Type == typeof(CreateObjectDto))
        {
            schema.Example = new JsonObject
            {
                ["objectTypeId"] = "paste an id from GET /workspaces/{workspaceId}/object-types"
            };
        }

        return Task.CompletedTask;
    });
});

// Validate Supabase access tokens on [Authorize] endpoints.
// Supabase publishes its public signing keys, so no secret is needed.
var supabaseUrl = builder.Configuration["SUPABASE_URL"] ?? throw new InvalidOperationException("SUPABASE_URL not found.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    // Downloads {Authority}/.well-known/openid-configuration -> issuer + public keys
    options.Authority = $"{supabaseUrl}/auth/v1";
    options.TokenValidationParameters.ValidAudience = "authenticated"; // Supabase's audience for logged-in users
    options.MapInboundClaims = false; // Keep Supabase's claim names 
    options.SaveToken = true;
});
builder.Services.AddAuthorization();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// 2. Configure the HTTP request pipeline with middleware and map endpoints.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        // UI needs to know where the OpenAPI endpoint (JSON API description) is
        options.SwaggerEndpoint("/openapi/v1.json", "Simulacrum API");
    });
}

app.UseHttpsRedirection();
app.UseAuthentication(); // Checks identity from token
app.UseAuthorization(); // Checks if the identified user has correct permissions (enforces [Authorize])
app.MapControllers();

// 3. Start the server and listen for incoming HTTP requests.
app.Run();
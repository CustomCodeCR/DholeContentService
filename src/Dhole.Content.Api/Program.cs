using CustomCodeFramework.Api.DependencyInjection;
using CustomCodeFramework.Api.Swagger;
using CustomCodeFramework.Core.Abstractions;
using Dhole.Content.Api.Authorization;
using Dhole.Content.Api.Endpoints;
using Dhole.Content.Api.Middleware;
using Dhole.Content.Application.DependencyInjection;
using Dhole.Content.Infrastructure.DependencyInjection;
using Dhole.Content.Infrastructure.Time;
using Dhole.Content.Persistence.DbContexts;
using Dhole.Content.Persistence.DependencyInjection;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
// Match the finite ecosystem header budget for granular JWT claims.
builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestHeadersTotalSize = 128 * 1024;
    options.Limits.Http2.MaxRequestHeaderFieldSize = 128 * 1024;
});
const string CorsPolicyName = "DholeWebCors";
builder.Services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();
builder.Services.AddCustomCodeApiWithSwagger(title: "Dhole Corporate Email Signatures", version: "v1");
builder.Services.AddCors(options => options.AddPolicy(CorsPolicyName, policy =>
{
    var origins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
    if (origins.Length > 0) policy.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod();
    else policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
}));
builder.Services.AddApplication();
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddInfrastructure(builder.Configuration);
var app = builder.Build();
app.UseCustomCodeApi();
app.UseCors(CorsPolicyName);
if (app.Environment.IsDevelopment()) app.UseCustomCodeSwagger();
app.MapGet("/health", async (ServiceDbContext db, CancellationToken ct) =>
{
    var healthy = false; try { healthy = await db.Database.CanConnectAsync(ct); } catch { }
    return Results.Json(new { service = "DholeContentService", module = "email-signatures", version = typeof(EmailSignatureEndpoints).Assembly.GetName().Version?.ToString(3), status = healthy ? "Healthy" : "Unhealthy", database = healthy ? "Connected" : "Unavailable", timestamp = DateTimeOffset.UtcNow }, statusCode: healthy ? 200 : 503);
}).AllowAnonymous();
app.UseAuthentication();
app.UseMiddleware<AuditExecutionContextMiddleware>();
app.UseAuthorization();
app.UseMiddleware<AuditEndpointMiddleware>();
// The legacy CMS, public publishing, media and gRPC surfaces are retired.
app.MapEmailSignatureEndpoints();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ServiceDbContext>();
    await db.Database.MigrateAsync();
}
// Dhole API Manager: authenticated runtime inventory, not a public proxy.
app.MapGet("/api/internal/third-party-route-catalog", (HttpContext http) =>
{
    if (!RouteCatalogAuthorization.Allows(http)) return (IResult)Results.StatusCode(StatusCodes.Status403Forbidden);
    var routes = new List<object>();
    foreach (var source in ((Microsoft.AspNetCore.Routing.IEndpointRouteBuilder)app).DataSources)
        foreach (var endpoint in source.Endpoints.OfType<Microsoft.AspNetCore.Routing.RouteEndpoint>())
        {
            var methods = endpoint.Metadata.GetMetadata<Microsoft.AspNetCore.Routing.HttpMethodMetadata>()?.HttpMethods;
            if (methods is null || endpoint.RoutePattern.RawText is not { } path) continue;
            foreach (var method in methods)
                if (method is "GET" or "POST" or "PUT" or "PATCH" or "DELETE")
                    routes.Add(new { method, path = "/" + path.TrimStart('/') });
        }
    return (IResult)Results.Ok(routes);
}).RequireAuthorization().ExcludeFromDescription();

await app.RunAsync();

using System.Globalization;
using System.Reflection;
using System.Security.Claims;
using Kritis.Api.Authentication;
using Kritis.Application.Authorization;
using Kritis.Application.Documents;
using Kritis.Infrastructure.Authorization;
using Kritis.Infrastructure.Documents;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using Serilog;
using Serilog.Events;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddEnvironmentVariables(prefix: "KRITIS_");

builder.Host.UseSerilog((ctx, services, cfg) =>
{
  cfg.MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .Enrich.WithProperty("service.name", ctx.HostingEnvironment.ApplicationName)
    .Enrich.WithProperty("service.version", ThisAssemblyVersion.Value)
    .WriteTo.Console(formatProvider: CultureInfo.InvariantCulture);
});

builder.Services.AddOptions<AuthOptions>()
  .Bind(builder.Configuration.GetSection("Auth"))
  .ValidateDataAnnotations()
  .ValidateOnStart();

builder.Services.AddOptions<OpenFgaOptions>()
  .Bind(builder.Configuration.GetSection("OpenFga"))
  .ValidateDataAnnotations()
  .ValidateOnStart();

builder.Services.AddAuthentication("KritisAuth")
  .AddPolicyScheme("KritisAuth", "Selects Dev or JWT auth", options =>
  {
    options.ForwardDefaultSelector = ctx =>
    {
      var auth = ctx.RequestServices.GetRequiredService<IOptions<AuthOptions>>().Value;
      return auth.Enabled ? JwtBearerDefaults.AuthenticationScheme : DevAuthenticationHandler.SchemeName;
    };
  })
  .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
  {
    var jwt = builder.Configuration.GetSection("Auth:Jwt").Get<AuthOptions.JwtOptions>() ?? new AuthOptions.JwtOptions();
    options.Authority = jwt.Authority;
    options.Audience = jwt.Audience;
    options.RequireHttpsMetadata = jwt.RequireHttpsMetadata;
    options.TokenValidationParameters.ValidateIssuer = true;
    options.TokenValidationParameters.ValidateAudience = true;
    options.TokenValidationParameters.ValidateLifetime = true;
    options.TokenValidationParameters.RoleClaimType = "roles";
    options.TokenValidationParameters.ClockSkew = TimeSpan.FromMinutes(2);
    options.MapInboundClaims = false;
  })
  .AddScheme<AuthenticationSchemeOptions, DevAuthenticationHandler>(DevAuthenticationHandler.SchemeName, _ => { });

builder.Services.AddAuthorization(options =>
{
  options.AddPolicy(Policies.DocumentsRead, p => p.RequireRole(AppRoles.Admin, AppRoles.Reader, AppRoles.Writer));
  options.AddPolicy(Policies.DocumentsWrite, p => p.RequireRole(AppRoles.Admin, AppRoles.Writer));
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o => o.SwaggerDoc("v1", new() { Title = "Kritis API", Version = "v1" }));
builder.Services.AddHealthChecks();

// Demo wiring (replace with proper persistence in a real service).
builder.Services.AddSingleton<IDocumentRepository, InMemoryDocumentRepository>();
builder.Services.AddSingleton<IDocumentAuthorizationService, DocumentAuthorizationService>();
builder.Services.AddSingleton<IOpenFgaClient, OpenFgaClientFacade>();

var app = builder.Build();

app.UseSerilogRequestLogging();

app.Use(async (ctx, next) =>
{
  // Basic hardening headers (best-effort; for full coverage prefer a dedicated middleware / reverse proxy config).
  ctx.Response.Headers["X-Content-Type-Options"] = "nosniff";
  ctx.Response.Headers["X-Frame-Options"] = "DENY";
  ctx.Response.Headers["Referrer-Policy"] = "no-referrer";
  await next().ConfigureAwait(false);
});

if (app.Environment.IsDevelopment())
{
  app.UseSwagger();
  app.UseSwaggerUI(o => o.SwaggerEndpoint("/swagger/v1/swagger.json", "Kritis API v1"));
}

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/ops/health", () => Results.Ok(new { status = "ok" }))
  .AllowAnonymous();

app.MapHealthChecks("/ops/health/live", new HealthCheckOptions { Predicate = _ => false })
  .AllowAnonymous();
app.MapHealthChecks("/ops/health/ready", new HealthCheckOptions { Predicate = _ => true })
  .AllowAnonymous();

app.MapGet("/ops/info", (HttpContext http) =>
{
  // Traceability: requirements->commit->deployment.
  // - Commit/build IDs injected by pipeline into container env.
  // - Pod identifiers injected via Kubernetes Downward API env vars.
  var info = new
  {
    service = "kritis-api",
    version = ThisAssemblyVersion.Value,
    gitSha = Environment.GetEnvironmentVariable("GIT_SHA"),
    buildId = Environment.GetEnvironmentVariable("BUILD_ID"),
    requirementId = Environment.GetEnvironmentVariable("REQUIREMENT_ID"),
    pod = new
    {
      name = Environment.GetEnvironmentVariable("POD_NAME"),
      uid = Environment.GetEnvironmentVariable("POD_UID"),
      node = Environment.GetEnvironmentVariable("NODE_NAME"),
      @namespace = Environment.GetEnvironmentVariable("POD_NAMESPACE")
    },
    user = http.User.Identity?.IsAuthenticated == true
      ? new
      {
        sub = http.User.FindFirst("sub")?.Value ?? http.User.FindFirst(ClaimTypes.NameIdentifier)?.Value,
        name = http.User.Identity?.Name,
        roles = http.User.FindAll("roles").Select(c => c.Value).ToArray()
      }
      : null
  };

  return Results.Ok(info);
}).RequireAuthorization();

app.MapGet("/api/documents/{id:guid}", async (Guid id, HttpContext http, IDocumentRepository repo, IDocumentAuthorizationService authz) =>
{
  var doc = await repo.GetAsync(id, http.RequestAborted).ConfigureAwait(false);
  if (doc is null) return Results.NotFound();

  var allowed = await authz.CanReadAsync(http.User, doc, http.RequestAborted).ConfigureAwait(false);
  return allowed ? Results.Ok(doc) : Results.Forbid();
}).RequireAuthorization(Policies.DocumentsRead);

app.MapPost("/api/documents", async (CreateDocumentRequest request, HttpContext http, IDocumentRepository repo, IDocumentAuthorizationService authz) =>
{
  var allowed = await authz.CanWriteAsync(http.User, http.RequestAborted).ConfigureAwait(false);
  if (!allowed) return Results.Forbid();

  var doc = DocumentDto.CreateNew(request.Title, request.Body, ownerSubject: http.User.GetSubject());
  await repo.UpsertAsync(doc, http.RequestAborted).ConfigureAwait(false);
  return Results.Created($"/api/documents/{doc.Id}", doc);
}).RequireAuthorization(Policies.DocumentsWrite);

app.Run();

[System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1515:Consider making public types internal")]
public partial class Program { }

file static class ThisAssemblyVersion
{
  public static string Value { get; } =
    Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
    ?? Assembly.GetExecutingAssembly().GetName().Version?.ToString()
    ?? "0.0.0";
}

file static class ClaimsPrincipalExtensions
{
  public static string GetSubject(this ClaimsPrincipal principal) =>
    principal.FindFirst("sub")?.Value
    ?? principal.FindFirst(ClaimTypes.NameIdentifier)?.Value
    ?? "anonymous";
}


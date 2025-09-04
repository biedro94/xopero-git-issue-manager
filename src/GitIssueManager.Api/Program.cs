using System.Reflection;
using System.Text.Json.Serialization;
using GitIssueManager.Api.Middleware;
using GitIssueManager.Core.Ports;
using GitIssueManager.Core.Services;
using GitIssueManager.Infrastructure.Configuration;
using GitIssueManager.Infrastructure.Factories;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});
builder.Services.Configure<GitServiceOptions>("GitHub",
    builder.Configuration.GetSection("GitServices:GitHub"));
builder.Services.Configure<GitServiceOptions>("Bitbucket",
    builder.Configuration.GetSection("GitServices:Bitbucket"));
builder.Services.AddHttpClient();
builder.Services.AddScoped<IIssueService, IssueService>();
builder.Services.AddScoped<IGitServiceFactory, GitServiceFactory>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Git Issue Manager API",
        Version = "v1",
        Description = "API for managing issues across GitHub and Bitbucket repositories",
        Contact = new OpenApiContact
        {
            Name = "Git Issue Manager",
            Email = "support@gitissuemanager.com"
        }
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
});

builder.Services.AddHealthChecks();
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Git Issue Manager API v1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health");
app.Run();

// Make Program class accessible for testing
public partial class Program { }
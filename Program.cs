using MCPDemo.McpServer.Models;
using MCPDemo.McpServer.Services;

var builder = WebApplication.CreateBuilder(args);

// Register HttpClient for ApiService
builder.Services.AddHttpClient<ApiService>();

// Add CORS for development
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddMcpServer() // Initialize MCP Server
    .WithHttpTransport()
    .WithToolsFromAssembly()
    .WithPromptsFromAssembly();

var app = builder.Build();

//for development purposes only
if (app.Environment.IsDevelopment())
{
    app.MapGet("/test", () => Results.Ok("MCP Server is running."));
}

app.UseCors("AllowAll");

app.MapMcp();  // Map MCP endpoints

app.Run();

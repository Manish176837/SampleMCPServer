using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Existing say_hello tool
app.MapPost("/mcp/invoke", ([FromBody] ToolInvocationRequest request) =>
{
    if (request.ToolName == "say_hello")
    {
        var name = request.Arguments["name"]?.ToString() ?? "World";
        return Results.Ok(new { message = $"Hello {name} from MCP server" });
    }

    // NEW TOOL: GetServerTime
    if (request.ToolName == "get_server_time")
    {
        return Results.Ok(new { message = DateTime.UtcNow.ToString("O") });
    }

    return Results.BadRequest("Unknown tool");
});

app.MapGet("/mcp/tools", () =>
{
    return Results.Ok(new[]
    {
        new
        {
            name = "say_hello",
            description = "Returns a greeting message for a given name",
            input_schema = new { type = "object", properties = new { name = new { type = "string", description = "Name to greet" } }, required = new[] { "name" } }
        },
        new
        {
            name = "get_server_time",
            description = "Returns the current UTC time from the server",
            input_schema = new { type = "object", properties = new { name = new { type = "string", description = "Name to greet" } }, required = Array.Empty<string>() }
        }
    });
});

app.Run();

record ToolInvocationRequest(string ToolName, Dictionary<string, object> Arguments);

using System.Net.Http.Json;

public class McpClient
{
    private readonly HttpClient _http;

    public McpClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<string> SayHelloAsync(string name)
    {
        var response = await _http.PostAsJsonAsync("/mcp/invoke", new
        {
            toolName = "say_hello",
            arguments = new Dictionary<string, object>
            {
                { "name", name }
            }
        });

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<McpResult>();
        return result!.Message;
    }

    public async Task<string> GetServerTimeAsync()
    {
        var response = await _http.PostAsJsonAsync("/mcp/invoke", new
        {
            toolName = "get_server_time",
            arguments = new Dictionary<string, object>
            {
            }
        });

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<McpResult>();
        return result!.Message.ToString();
    }
}

public record McpResult(string Message);

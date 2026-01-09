using Microsoft.SemanticKernel;

public class HelloPlugin
{
    private readonly McpClient _mcp;

    public HelloPlugin(McpClient mcp)
    {
        _mcp = mcp;
    }

    [KernelFunction]
    public async Task<string> SayHello(string name)
    {
        Console.WriteLine($"[Plugin] Calling MCP for name={name}");
        return await _mcp.SayHelloAsync(name);
    }

    [KernelFunction]
    public async Task<string> GetServerTime()
    {
        Console.WriteLine($"[Plugin] Calling MCP for server time");
        return await _mcp.GetServerTimeAsync();
    }
}

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using System.Net.Http.Json;

// ----------------------
// 1. Load configuration
// ----------------------
var config = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", optional: false)
    .Build();

var azureOpenAiSection = config.GetSection("AzureOpenAI");

// ----------------------
// 2. Create Kernel Builder
// ----------------------
var builder = Kernel.CreateBuilder();

// ----------------------
// 3. Register Azure OpenAI
// ----------------------
builder.AddAzureOpenAIChatCompletion(
    deploymentName: azureOpenAiSection["DeploymentName"]!,
    endpoint: azureOpenAiSection["Endpoint"]!,
    apiKey: azureOpenAiSection["ApiKey"]!
);

// 4. MCP HttpClient
builder.Services.AddHttpClient<McpClient>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5186");
});

// ----------------------
// 5. Build Kernel
// ----------------------
builder.Plugins.AddFromType<HelloPlugin>();
var kernel = builder.Build();

// ----------------------
// 6. MCP TOOL Registration
// ----------------------
//var httpClient = kernel.Services
//    .GetRequiredService<IHttpClientFactory>()
//    .CreateClient("mcp");

//kernel.Plugins.AddFromFunctions(
//    "UtilityTools",
//    new[]
//    {
//        KernelFunctionFactory.CreateFromMethod(
//            async () =>
//            {
//                var payload = new
//                {
//                    ToolName = "get_server_time",
//                    Arguments = new Dictionary<string, object>()
//                };

//                var response = await httpClient.PostAsJsonAsync("/mcp/invoke", payload);
//                response.EnsureSuccessStatusCode();

//                var result = await response.Content.ReadFromJsonAsync<Dictionary<string, object>>();

//                return result!["time"]?.ToString() ?? "No time returned";
//            },
//            functionName: "GetServerTime",
//            description: "Returns the current UTC time from the server"
//        )
//    }
//);


// 7. Prompt Invocation
var executionSettings = new OpenAIPromptExecutionSettings
{
    ToolCallBehavior = ToolCallBehavior.AutoInvokeKernelFunctions
};

var arguments = new KernelArguments
{
    ExecutionSettings = new Dictionary<string, PromptExecutionSettings>
    {
        { "default", executionSettings }
    }
};


var prompt1 = """
Say hello to Manish using the available tools
""";

var prompt2 = """
What is the current UTC time from the server?
""";

var result1 = await kernel.InvokePromptAsync(
    prompt1,
    arguments
);

Console.WriteLine(result1);

var result2 = await kernel.InvokePromptAsync(
    prompt2,
    arguments
);

Console.WriteLine(result2);
Console.ReadLine();

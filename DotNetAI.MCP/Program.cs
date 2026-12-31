using DotNetAI.MCP.Tools;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder(args);
builder.Logging.ClearProviders();
builder.Logging.AddConsole(options => options.LogToStandardErrorThreshold = LogLevel.Trace);

// HttpClient → calls DotNetAI.Api for the RAG tool
builder.Services.AddHttpClient("DotNetAI", client =>
{
    client.BaseAddress = new Uri("https://localhost:44353");
});

// Register MCP server + all tools
builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithTools<WeatherTools>()
    .WithTools<StockTools>()
    .WithTools<RagTools>();

await builder.Build().RunAsync();
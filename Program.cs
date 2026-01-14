using System.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ModelContextProtocol.Server;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddMcpServer().WithStdioServerTransport().WithToolsFromAssembly();
await builder.Build().RunAsync();


[McpServerToolType]
public static class Tools
{
    [McpServerTool, Description("Return current UTC time (ISO 8601)")]
    public static string Now() => DateTime.UtcNow.ToString("o") + "Hello";
}
using MCP.Infrastructure.Options;
using MCP.Infrastructure.Registration;
using MCP.Server.ErrorHandler;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Formatting.Json;
using Serilog.Sinks.RollingFile;


// Create the application host with default (null) settings
var builder = Host.CreateEmptyApplicationBuilder(settings: null);
// Register MCP server and its configuration
builder.Services
    .AddMcpServer()                          // Adds the MCP server core
    .WithStdioServerTransport()             // Uses STDIO transport for input/output
    .WithToolsFromAssembly();              // Loads MCP tools from the current assembly

// Register application infrastructure services (e.g., handlers, utilities, etc.)
builder.Services.AddInfraServices();

// Register error handler as a singleton dependency
builder.Services.AddSingleton<IErrorHandler, ErrorHandler>();


// Load configuration from appsettings.json (not optional and reload on file change)
builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

// Set up Serilog logger configuration
Serilog.Log.Logger = new LoggerConfiguration().WriteTo.Sink(new RollingFileSink(
    pathFormat: Path.Combine("./Logs", "Logs.json"),             // Log file path and name
    textFormatter: new JsonFormatter(renderMessage: true),      // Use JSON format and include message content
    fileSizeLimitBytes: 1000 * 1000 * 20,                      // File size limit: 20 MB
    retainedFileCountLimit: 3,                                // Keep up to 3 log files (rotate when full)
  shared: true))                                             // Allow log file to be shared across processes
  .CreateLogger();                                          // Create the logger instance

// Bind "WeatherApi" section from appsettings.json to WeatherApiOptions class
builder.Services.Configure<WeatherApiOptions>(
    builder.Configuration.GetSection("WeatherApi")
);
// Build and run the application asynchronously
await builder.Build().RunAsync();
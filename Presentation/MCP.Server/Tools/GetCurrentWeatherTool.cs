using MCP.Application.Abstractions;
using MCP.Application.Handlers;
using MCP.Application.Queries;
using MCP.Server.ErrorHandler;
using ModelContextProtocol.Server;
using Serilog;
using System.ComponentModel;

namespace MCP.Server.Tools
{
    /// <summary>
    /// Represents an MCP server tool used to retrieve the current weather for a given city.
    /// </summary>
    [McpServerToolType]
    public class GetCurrentWeatherTool : McpToolBase
    {

        GetCurrentWeatherHandler handler;
        IErrorHandler errorHandler;
        /// <summary>
        /// Initializes the GetCurrentWeatherTool with a specific handler to process the weather request.
        /// </summary>
        /// <param name="handler">The handler responsible for processing the current weather query.</param>
        /// <param name="errorHandler">The handler responsible for for handling errors.</param>


        public GetCurrentWeatherTool(GetCurrentWeatherHandler handler, IErrorHandler errorHandler)
        {
            this.handler = handler;
            this.errorHandler = errorHandler;
        }


        /// <summary>
        /// Invokes the tool to get the current weather for the specified city.
        /// </summary>
        /// <param name="City">The name of the city to fetch the current weather for.</param>
        /// <returns>A task that returns the current weather data as a string.</returns>
        [McpServerTool(Name ="GetCurrentWeather"), Description("Get the current weather in a city")]
        public async Task<string> InvokeAsync(string City)
        {
           
            return await errorHandler.HandleAsync(async () =>
            {
                var result = await handler.Handle(new GetCurrentWeatherQuery(City));
                Log.Information("Getting current weather for city:{City}. result: {result}", City,result);
                return result;
            });

            
        }

        
    }
}

using MCP.Application.Abstractions;
using MCP.Application.Handlers;
using MCP.Application.Queries;
using MCP.Infrastructure.Services;
using MCP.Server.ErrorHandler;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;
using Serilog;
using System.ComponentModel;

namespace MCP.Server.Tools
{
    /// <summary>
    /// Represents an MCP server tool for retrieving weather forecast data for a specific city and day.
    /// </summary>
    [McpServerToolType]
    public class GetWeatherForecastTool : McpToolBase
    {
        GetWeatherForecastHandler handler;
        IErrorHandler errorHandler; 

        /// <summary>
        /// Initializes a new instance of the <see cref="GetWeatherForecastTool"/> class with the specified forecast handler.
        /// </summary>
        /// <param name="handler">The handler responsible for processing weather forecast queries.</param>
        /// <param name="errorHandler">The handler responsible for for handling errors.</param>
        
        public GetWeatherForecastTool(GetWeatherForecastHandler handler, IErrorHandler errorHandler )
        {
            this.handler = handler;
            this.errorHandler = errorHandler;
            
        }

        /// <summary>
        /// Invokes the tool to retrieve weather forecast data for the specified city and day.
        /// </summary>
        /// <param name="city">The name of the city to get the forecast for.</param>
        /// <param name="day">The day for which the forecast is requested (e.g., "today", "tomorrow").</param>
        /// <returns>A task representing the asynchronous operation, containing the forecast information as a string.</returns>

        [McpServerTool(Name = "GetWeatherForecast"), Description("Get Weather Forecast")]
        public override async Task<string> InvokeAsync(string city,string day)
        {
          
            return await errorHandler.HandleAsync(async () =>
            {
                var result = await handler.Handle(new GetWeatherForecastQuery(city, day));
                Log.Information("Getting weather forecast for city:{city}, for day: {day}. result: {result}", city, day,result);
                return result;
            });
        }

    }
}

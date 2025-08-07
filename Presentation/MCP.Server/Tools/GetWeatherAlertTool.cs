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
    /// Represents an MCP server tool used to retrieve weather alerts for a specified city.
    /// </summary>
    [McpServerToolType]
    public class GetWeatherAlertTool : McpToolBase
    {
        GetWeatherAlertHandler handler;
        IErrorHandler errorHandler;

        /// <summary>
        /// Initializes a new instance of the <see cref="GetWeatherAlertTool"/> class with the specified alert handler.
        /// </summary>
        /// <param name="handler">The handler responsible for processing weather alert queries.</param>
        /// <param name="errorHandler">The handler responsible for for handling errors.</param>
        public GetWeatherAlertTool(GetWeatherAlertHandler handler, IErrorHandler errorHandler)
        {
            this.handler = handler;
            this.errorHandler = errorHandler;
        }

        /// <summary>
        /// Invokes the tool to retrieve weather alerts for the given city.
        /// </summary>
        /// <param name="city">The name of the city for which to get weather alerts.</param>
        /// <returns>A task that returns the alert data as a string.</returns>
        [McpServerTool(Name = "GetWeatherAlert"), Description("Get Weather Alert")]
        public override async Task<string> InvokeAsync(string city)
        {
           
            return await errorHandler.HandleAsync(async () =>
            {
                var result = await handler.Handle(new GetWeatherAlertQuery(city));
                Log.Information("Getting Alert data for city: {city}. result: {result}", city,result);
                return result;
            });
          
        }
    }
}

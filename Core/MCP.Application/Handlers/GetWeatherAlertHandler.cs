using MCP.Application.Interfaces;
using MCP.Application.Queries;

namespace MCP.Application.Handlers
{
    /// <summary>
    /// Handles the logic for retrieving weather alerts for a specified city.
    /// Acts as a bridge between the incoming alert query and the weather service layer.
    /// </summary>
    public class GetWeatherAlertHandler
    {
        /// <summary>
        /// Service used to retrieve weather alert data.
        /// </summary>
        private readonly IWeatherService _weatherService;

        /// <summary>
        /// Initializes a new instance of the <see cref="GetWeatherAlertHandler"/> class.
        /// </summary>
        /// <param name="weatherService">The weather service dependency used to fetch alerts.</param>
        public GetWeatherAlertHandler(IWeatherService weatherService)
        {
            _weatherService = weatherService;
        }

        /// <summary>
        /// Handles the query to retrieve weather alerts for the specified city.
        /// </summary>
        /// <param name="query">The query object containing the city name.</param>
        /// <returns>A task representing the asynchronous operation. The task result is a string containing alert information.</returns>
        public async Task<string> Handle(GetWeatherAlertQuery query)
        {
            return await _weatherService.GetWeatherAlerts(query.City);
        }
    }
}

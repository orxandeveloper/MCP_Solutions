using MCP.Application.Interfaces;
using MCP.Application.Queries;

namespace MCP.Application.Handlers
{
    /// <summary>
    /// Handles the logic for retrieving the current weather information for a given city.
    /// This class acts as a mediator between the weather query and the weather service.
    /// </summary>
    public class GetCurrentWeatherHandler
    {
        /// <summary>
        /// Service used to fetch current weather data.
        /// </summary>
        private readonly IWeatherService _weatherService;

        /// <summary>
        /// Initializes a new instance of the <see cref="GetCurrentWeatherHandler"/> class.
        /// </summary>
        /// <param name="weatherService">The weather service used to fetch current weather data.</param>
        public GetCurrentWeatherHandler(IWeatherService weatherService)
        {
            _weatherService = weatherService;
        }

        /// <summary>
        /// Handles the query to retrieve current weather for the specified city.
        /// </summary>
        /// <param name="query">The query containing the city information.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the weather data as a string.</returns>
        public async Task<string> Handle(GetCurrentWeatherQuery query)
        {
            return await _weatherService.GetCurrentWeatherAsync(query.City);
        }
    }
}

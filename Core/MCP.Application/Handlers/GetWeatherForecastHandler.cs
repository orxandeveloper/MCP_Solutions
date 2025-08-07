using MCP.Application.Interfaces;
using MCP.Application.Queries;

namespace MCP.Application.Handlers
{/// <summary>
 /// Handles the logic for retrieving the weather forecast for a specific city and day.
 /// This class coordinates between the forecast query and the weather service layer.
 /// </summary>
    public class GetWeatherForecastHandler
    {
        /// <summary>
        /// Service used to fetch weather forecast data.
        /// </summary>
        private readonly IWeatherService _weatherService;

        /// <summary>
        /// Initializes a new instance of the <see cref="GetWeatherForecastHandler"/> class.
        /// </summary>
        /// <param name="weatherService">The injected weather service used to fetch forecast data.</param>
        public GetWeatherForecastHandler(IWeatherService weatherService)
        {
            _weatherService = weatherService;
        }

        /// <summary>
        /// Handles the query to retrieve weather forecast for the specified city and day.
        /// </summary>
        /// <param name="query">The query object containing city and day information.</param>
        /// <returns>A task that represents the asynchronous operation. The task result is the forecast data as a string.</returns>
        public async Task<string> Handle(GetWeatherForecastQuery query)
        {
            return await _weatherService.GetWeatherForecast(query.city, query.day);
        }
    }
}

namespace MCP.Application.Queries
{
    /// <summary>
    /// Represents a query to retrieve the current weather for a specified city.
    /// Typically used as a request model passed to a handler or service.
    /// </summary>
    public class GetCurrentWeatherQuery
    {
        /// <summary>
        /// The name of the city for which current weather information is requested.
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetCurrentWeatherQuery"/> class with the specified city.
        /// </summary>
        /// <param name="city">The city name to retrieve weather data for.</param>
        public GetCurrentWeatherQuery(string city)
        {
            City = city;
        }
    }
}

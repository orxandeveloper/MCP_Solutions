namespace MCP.Application.Queries
{
    /// <summary>
    /// Represents a query to retrieve the weather forecast for a specific city and day.
    /// Used as a request model in forecast-related handlers or services.
    /// </summary>
    public class GetWeatherForecastQuery
    {
        /// <summary>
        /// The name of the city for which the weather forecast is requested.
        /// </summary>
        public string city { get; set; }

        /// <summary>
        /// The specific day for which the forecast is requested (e.g., "2025-08-05").
        /// </summary>
        public string day { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetWeatherForecastQuery"/> class
        /// with the specified city and day.
        /// </summary>
        /// <param name="city">The city to get the forecast for.</param>
        /// <param name="day">The day to get the forecast for.</param>
        public GetWeatherForecastQuery(string city, string day)
        {
            this.city = city;
            this.day = day;
        }
    }
}

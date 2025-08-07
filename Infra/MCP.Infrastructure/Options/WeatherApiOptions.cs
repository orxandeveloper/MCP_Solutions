namespace MCP.Infrastructure.Options
{
    /// <summary>
    /// Represents configuration settings for accessing external weather API endpoints.
    /// </summary>
    public class WeatherApiOptions
    {
        /// <summary>
        /// The API key used to authenticate requests to the weather API.
        /// </summary>
        public string ApiKey { get; set; }

        /// <summary>
        /// The endpoint URL for retrieving current weather data.
        /// </summary>
        public string CurrentApiUrl { get; set; }

        /// <summary>
        /// The endpoint URL for retrieving weather forecast data.
        /// </summary>
        public string ForecastApiUrl { get; set; }

        /// <summary>
        /// The endpoint URL for retrieving weather alert data.
        /// </summary>
        public string AlertApiUrl { get; set; }
    }

}

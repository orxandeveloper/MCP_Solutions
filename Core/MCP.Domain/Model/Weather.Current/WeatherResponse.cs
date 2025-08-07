namespace MCP.Domain.Model.Weather.Current
{
    /// <summary>
    /// Represents the response structure for a weather API request.
    /// Contains location and current temperature data.
    /// </summary>
    public class WeatherResponse
    {
        /// <summary>
        /// Gets or sets the location information of the requested weather data.
        /// </summary>
        public Location location { get; set; }

        /// <summary>
        /// Gets or sets the current temperature details of the location.
        /// </summary>
        public Current_temp current { get; set; }
    }
}

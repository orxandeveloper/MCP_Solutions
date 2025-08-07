namespace MCP.Domain.Model.Weather.Forecast
{
    /// <summary>
    /// Represents the response containing location information and weather forecast data.
    /// </summary>
    public class WeatherForecastResponse
    {
        /// <summary>
        /// Gets or sets the location information for the forecast.
        /// </summary>
        public Location Location { get; set; }

        /// <summary>
        /// Gets or sets the weather forecast data for the specified location.
        /// </summary>
        public Forecast Forecast { get; set; }
    }

}

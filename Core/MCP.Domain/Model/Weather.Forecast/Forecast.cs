namespace MCP.Domain.Model.Weather.Forecast
{
    /// <summary>
    /// Represents the weather forecast containing multiple days of forecast data.
    /// </summary>
    public class Forecast
    {
        /// <summary>
        /// Gets or sets the list of daily forecast information.
        /// </summary>
        public List<ForecastDay> Forecastday { get; set; }
    }

}

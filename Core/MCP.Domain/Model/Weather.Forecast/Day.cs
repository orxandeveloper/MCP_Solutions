namespace MCP.Domain.Model.Weather.Forecast
{
    /// <summary>
    /// Represents the daily weather data including temperature and condition description.
    /// </summary>
    public class Day
    {
        /// <summary>
        /// Gets or sets the maximum temperature in Celsius for the day.
        /// </summary>
        public double Maxtemp_c { get; set; }

        /// <summary>
        /// Gets or sets the minimum temperature in Celsius for the day.
        /// </summary>
        public double Mintemp_c { get; set; }

        /// <summary>
        /// Gets or sets the weather condition description (e.g., "Rain", "Sunny").
        /// </summary>
        public Condition Condition { get; set; }
    }

}

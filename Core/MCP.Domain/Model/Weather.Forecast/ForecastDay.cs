namespace MCP.Domain.Model.Weather.Forecast
{
    /// <summary>
    /// Represents a single day's forecast data including the date and daily weather details.
    /// </summary>
    public class ForecastDay
    {
        /// <summary>
        /// Gets or sets the date of the forecast in string format.
        /// </summary>
        public string Date { get; set; }

        /// <summary>
        /// Gets or sets the weather details for the day including temperatures and condition text.
        /// </summary>
        public Day Day { get; set; }
    }

}

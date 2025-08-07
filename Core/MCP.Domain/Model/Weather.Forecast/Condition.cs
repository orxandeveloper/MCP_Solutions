namespace MCP.Domain.Model.Weather.Forecast
{
    /// <summary>
    /// Represents the textual description of the current or forecasted weather condition.
    /// </summary>
    public class Condition
    {
        /// <summary>
        /// Gets or sets the weather condition as human-readable text (e.g., "Sunny", "Cloudy").
        /// </summary>
        public string Text { get; set; }
    }
}

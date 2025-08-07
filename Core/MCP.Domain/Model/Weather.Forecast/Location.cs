namespace MCP.Domain.Model.Weather.Forecast
{
    /// <summary>
    /// Represents a geographical location including city name and country.
    /// </summary>
    public class Location
    {
        /// <summary>
        /// Gets or sets the name of the city or location.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the name of the country.
        /// </summary>
        public string Country { get; set; }
    }
}

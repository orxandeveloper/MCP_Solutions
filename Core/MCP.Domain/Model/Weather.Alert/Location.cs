namespace MCP.Domain.Model.Weather.Alert
{
    /// <summary>
    /// Represents the location information related to a weather data response.
    /// Includes geographic, time zone, and regional details.
    /// </summary>
    public class Location
    {
        /// <summary>
        /// Name of the city or locality.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Region or administrative area within the country.
        /// </summary>
        public string Region { get; set; }

        /// <summary>
        /// Country name where the location is situated.
        /// </summary>
        public string Country { get; set; }

        /// <summary>
        /// Latitude coordinate of the location.
        /// </summary>
        public double Lat { get; set; }

        /// <summary>
        /// Longitude coordinate of the location.
        /// </summary>
        public double Lon { get; set; }

        /// <summary>
        /// Timezone identifier (e.g., "Asia/Baku").
        /// </summary>
        public string Tz_id { get; set; }

        /// <summary>
        /// Local time as a Unix epoch timestamp.
        /// </summary>
        public long Localtime_epoch { get; set; }

        /// <summary>
        /// Local time as a formatted string (e.g., "2025-08-03 05:47").
        /// </summary>
        public string Localtime { get; set; }
    }

}

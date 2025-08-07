namespace MCP.Domain.Model.Weather.Alert
{
    /// <summary>
    /// Represents the full response for a weather alert request,
    /// containing location details and a list of active alerts.
    /// </summary>
    public class WeatherAlertResponse
    {
        /// <summary>
        /// Contains geographical and time zone information about the location.
        /// </summary>
        public Location Location { get; set; }

        /// <summary>
        /// Contains the list of weather alerts related to the location.
        /// </summary>
        public Alerts Alerts { get; set; }
    }

}

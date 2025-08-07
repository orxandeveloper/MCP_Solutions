namespace MCP.Domain.Model.Weather.Alert
{
    /// <summary>
    /// Represents a container for multiple weather alerts.
    /// Typically corresponds to the "alerts" section in the weather API response.
    /// </summary>
    public class Alerts
    {
        /// <summary>
        /// A list of individual weather alerts or warnings.
        /// </summary>
        public List<Alert> Alert { get; set; }
    }

}

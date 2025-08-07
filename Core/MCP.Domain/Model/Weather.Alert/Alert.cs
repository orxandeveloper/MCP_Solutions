namespace MCP.Domain.Model.Weather.Alert
{

    /// <summary>
    /// Represents a weather alert or warning with full metadata provided by the weather API.
    /// </summary>
    public class Alert
    {
        /// <summary>
        /// The title or summary of the alert.
        /// </summary>
        public string Headline { get; set; }

        /// <summary>
        /// The type of message (e.g., "Alert", "Update", "Cancel").
        /// </summary>
        public string Msgtype { get; set; }

        /// <summary>
        /// The severity level of the alert (e.g., "Moderate", "Severe").
        /// </summary>
        public string Severity { get; set; }

        /// <summary>
        /// How urgent the alert is (e.g., "Immediate", "Expected").
        /// </summary>
        public string Urgency { get; set; }

        /// <summary>
        /// The affected geographical areas.
        /// </summary>
        public string Areas { get; set; }

        /// <summary>
        /// The category of the alert (e.g., "Met" for meteorological).
        /// </summary>
        public string Category { get; set; }

        /// <summary>
        /// How certain the alert is to occur (e.g., "Likely", "Observed").
        /// </summary>
        public string Certainty { get; set; }

        /// <summary>
        /// The type of event (e.g., "Flood Warning", "Storm Alert").
        /// </summary>
        public string Event { get; set; }

        /// <summary>
        /// Additional notes provided by the issuing authority.
        /// </summary>
        public string Note { get; set; }

        /// <summary>
        /// When the alert becomes effective (start date/time).
        /// </summary>
        public string Effective { get; set; }

        /// <summary>
        /// When the alert expires (end date/time).
        /// </summary>
        public string Expires { get; set; }

        /// <summary>
        /// Detailed description of the weather threat.
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// Instructions or recommended actions for the public.
        /// </summary>
        public string Instruction { get; set; }
    }
}

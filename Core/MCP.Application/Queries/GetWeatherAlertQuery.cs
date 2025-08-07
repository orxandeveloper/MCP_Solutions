namespace MCP.Application.Queries
{
    /// <summary>
    /// Represents a query to retrieve weather alerts for a specific city.
    /// Used as a request model in alert-related handlers or services.
    /// </summary>
    public class GetWeatherAlertQuery
    {
        /// <summary>
        /// The name of the city to check for weather alerts.
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetWeatherAlertQuery"/> class with the specified city.
        /// </summary>
        /// <param name="city">The city for which alerts are requested.</param>
        public GetWeatherAlertQuery(string city)
        {
            City = city;
        }
    }

}
